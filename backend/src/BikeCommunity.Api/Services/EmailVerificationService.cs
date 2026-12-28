
using BikeCommunity.Api.Data;
using BikeCommunity.Api.Enums;
using BikeCommunity.Api.Modules.Users.Domain;
using BikeCommunity.Api.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace BikeCommunity.Api.Services;

public enum VerificationResult
{
    Success,
    InvalidCode,
    Expired,
    TooManyAttempts,
    NotFound,
    ResendCooldown
}

public class EmailVerificationService
{
    private readonly ApplicationDbContext _dbContext;
    private readonly EmailVerificationCodeService _codeService;
    private readonly EmailVerificationOptions _options;
    private readonly TimeProvider _timeProvider;

    public EmailVerificationService(
        ApplicationDbContext dbContext,
        EmailVerificationCodeService codeService,
        IOptions<EmailVerificationOptions> options,
        TimeProvider timeProvider)
    {
        _dbContext = dbContext;
        _codeService = codeService;
        _options = options.Value;
        _timeProvider = timeProvider;
    }

    public async Task<(string? Code, VerificationResult Result)> CreateCodeAsync(
        ApplicationUser user,
        EmailVerificationPurpose purpose)
    {
        ArgumentNullException.ThrowIfNull(user);

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(
                System.Data.IsolationLevel.Serializable
            );

        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var latestCode = await _dbContext.EmailVerificationCodes
            .Where(code =>
                code.UserId == user.Id &&
                code.Purpose == purpose)
            .OrderByDescending(code => code.CreatedAtUtc)
            .FirstOrDefaultAsync();

        if (latestCode != null &&
            (now - latestCode.CreatedAtUtc).TotalSeconds <
            _options.ResendCooldownSeconds)
        {
            return (null, VerificationResult.ResendCooldown);
        }

        var existingCodes = await _dbContext.EmailVerificationCodes
            .Where(code =>
                code.UserId == user.Id &&
                code.Purpose == purpose &&
                code.UsedAtUtc == null)
            .ToListAsync();

        foreach (var existingCode in existingCodes)
        {
            existingCode.UsedAtUtc = now;
        }

        var plainCode = _codeService.GenerateCode();

        var verificationCode = new EmailVerificationCode
        {
            UserId = user.Id,
            Purpose = purpose,
            CodeHash = _codeService.ComputeHash(plainCode),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddMinutes(
                _options.CodeExpirationMinutes
            ),
            FailedAttempts = 0
        };

        _dbContext.EmailVerificationCodes.Add(verificationCode);

        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();

        return (plainCode, VerificationResult.Success);
    }

    public async Task<VerificationResult> VerifyCodeAsync(
        ApplicationUser user,
        EmailVerificationPurpose purpose,
        string code)
    {
        ArgumentNullException.ThrowIfNull(user);

        var verificationCode = await _dbContext.EmailVerificationCodes
            .Where(item =>
                item.UserId == user.Id &&
                item.Purpose == purpose &&
                item.UsedAtUtc == null)
            .OrderByDescending(item => item.CreatedAtUtc)
            .FirstOrDefaultAsync();

        if (verificationCode == null)
        {
            return VerificationResult.NotFound;
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;

        if (verificationCode.ExpiresAtUtc <= now)
        {
            verificationCode.UsedAtUtc = now;
            await _dbContext.SaveChangesAsync();

            return VerificationResult.Expired;
        }

        if (verificationCode.FailedAttempts >=
            _options.MaxFailedAttempts)
        {
            verificationCode.UsedAtUtc = now;
            await _dbContext.SaveChangesAsync();

            return VerificationResult.TooManyAttempts;
        }

        if (!_codeService.VerifyCode(
            code,
            verificationCode.CodeHash))
        {
            verificationCode.FailedAttempts++;

            if (verificationCode.FailedAttempts >=
                _options.MaxFailedAttempts)
            {
                verificationCode.UsedAtUtc = now;
            }

            await _dbContext.SaveChangesAsync();

            return verificationCode.FailedAttempts >=
                   _options.MaxFailedAttempts
                ? VerificationResult.TooManyAttempts
                : VerificationResult.InvalidCode;
        }

        verificationCode.UsedAtUtc = now;

        await _dbContext.SaveChangesAsync();

        return VerificationResult.Success;
    }
}
