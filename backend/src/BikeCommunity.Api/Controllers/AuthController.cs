
using BikeCommunity.Api.Modules.Users.Contracts.Auth;
using BikeCommunity.Api.Enums;
using BikeCommunity.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BikeCommunity.Api.Modules.Users.Domain;
using BikeCommunity.Api.Constants;
using BikeCommunity.Api.Data;

namespace BikeCommunity.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly JwtTokenService _jwtTokenService;
    private readonly EmailVerificationService _emailVerificationService;
    private readonly EmailSenderService _emailSenderService;
    private readonly ILogger<AuthController> _logger;
    private readonly ApplicationDbContext _dbContext;

    public AuthController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        JwtTokenService jwtTokenService,
        EmailVerificationService emailVerificationService,
        EmailSenderService emailSenderService,
        ILogger<AuthController> logger,
        ApplicationDbContext dbContext)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
        _emailVerificationService = emailVerificationService;
        _emailSenderService = emailSenderService;
        _logger = logger;
        _dbContext = dbContext;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(
    [FromBody] RegisterRequest request,
    CancellationToken cancellationToken)
    {
        var user = new ApplicationUser
        {
            Email = request.Email.Trim(),
            UserName = request.Email.Trim(),
            DisplayName = request.DisplayName.Trim()
        };

        await using var transaction =
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);

        var createResult = await _userManager.CreateAsync(
            user,
            request.Password
        );

        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);

            var errors = createResult.Errors.Select(error => new
            {
                field = error.Code switch
                {
                    "DuplicateEmail" or "DuplicateUserName" => "email",
                    var code when code.StartsWith("Password") => "password",
                    _ => "general"
                },
                message = error.Description
            });

            return BadRequest(new { errors });
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            ApplicationRoles.User
        );

        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync(cancellationToken);

            throw new InvalidOperationException(
                $"Failed to assign default role to user {user.Id}."
            );
        }

        await transaction.CommitAsync(cancellationToken);

        var (verificationCode, verificationResult) =
            await _emailVerificationService.CreateCodeAsync(
                user,
                EmailVerificationPurpose.EmailConfirmation
            );

        if (verificationResult != VerificationResult.Success ||
            verificationCode is null)
        {
            throw new InvalidOperationException(
                $"Failed to create email verification code. Result: {verificationResult}."
            );
        }

        try
        {
            await _emailSenderService.SendVerificationCodeAsync(
                user.Email!,
                user.DisplayName,
                verificationCode,
                cancellationToken
            );
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to send registration verification email to user {UserId}.",
                user.Id
            );

            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new
                {
                    message = "Registration was successful, but the verification email could not be sent. Please try again later."
                }
            );
        }

        return Ok(new
        {
            message = "Registration successful. Please verify your email."
        });
    }


    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(
        [FromBody] VerifyEmailRequest request)
    {
        var email = request.Email.Trim();

        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return BadRequest(new
            {
                message = "Неправильна електронна пошта або код підтвердження."
            });
        }

        if (user.EmailConfirmed)
        {
            return BadRequest(new
            {
                message = "Електронну пошту вже підтверджено."
            });
        }

        var result = await _emailVerificationService.VerifyCodeAsync(
            user,
            EmailVerificationPurpose.EmailConfirmation,
            request.Code
        );

        if (result != VerificationResult.Success)
        {
            var message = result switch
            {
                VerificationResult.InvalidCode =>
                    "Неправильний код підтвердження.",

                VerificationResult.Expired =>
                    "Термін дії коду завершився. Запросіть новий код.",

                VerificationResult.TooManyAttempts =>
                    "Перевищено кількість спроб. Запросіть новий код.",

                VerificationResult.NotFound =>
                    "Код підтвердження не знайдено. Запросіть новий код.",

                _ => "Не вдалося підтвердити електронну пошту."
            };

            return BadRequest(new { message });
        }

        user.EmailConfirmed = true;
        var confirmResult = await _userManager.UpdateAsync(user);
        if (!confirmResult.Succeeded)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = "Не вдалося підтвердити електронну пошту."
            });
        }

        return Ok(new
        {
            message = "Електронну пошту успішно підтверджено. Тепер ви можете увійти в акаунт."
        });
    }


    [HttpPost("resend-verification")]
    public async Task<IActionResult> ResendVerification(
        [FromBody] ResendVerificationRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();

        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return BadRequest(new
            {
                message = "Користувача з такою електронною поштою не знайдено."
            });
        }

        if (user.EmailConfirmed)
        {
            return BadRequest(new
            {
                message = "Електронну пошту вже підтверджено."
            });
        }

        var verification = await _emailVerificationService.CreateCodeAsync(
            user,
            EmailVerificationPurpose.EmailConfirmation
        );

        if (verification.Result == VerificationResult.ResendCooldown)
        {
            return StatusCode(StatusCodes.Status429TooManyRequests, new
            {
                message = "Зачекайте перед повторним надсиланням коду."
            });
        }

        if (verification.Code is null)
        {
            _logger.LogError(
                "Failed to create an email verification code for user {UserId}. Result: {Result}",
                user.Id,
                verification.Result
            );

            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = "Не вдалося створити код підтвердження."
            });
        }

        try
        {
            await _emailSenderService.SendVerificationCodeAsync(
                user.Email!,
                user.DisplayName,
                verification.Code,
                cancellationToken
            );
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to resend an email verification code to user {UserId}",
                user.Id
            );

            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                message = "Не вдалося надіслати лист. Спробуйте пізніше."
            });
        }

        return Ok(new
        {
            message = "Новий код підтвердження надіслано на електронну пошту."
        });
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request)
    {
        var email = request.Email.Trim();

        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return Unauthorized(new
            {
                message = "Неправильна електронна пошта або пароль."
            });
        }

        if (!user.EmailConfirmed)
        {
            return Unauthorized(new
            {
                message = "Спочатку підтвердіть електронну пошту."
            });
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: true
        );

        if (result.IsLockedOut)
        {
            return StatusCode(StatusCodes.Status423Locked, new
            {
                message = "Акаунт тимчасово заблоковано через велику кількість невдалих спроб входу."
            });
        }

        if (!result.Succeeded)
        {
            return Unauthorized(new
            {
                message = "Неправильна електронна пошта або пароль."
            });
        }

        var tokenResult = await _jwtTokenService.GenerateTokenAsync(user);

        return Ok(new LoginResponse
        {
            AccessToken = tokenResult.AccessToken,
            ExpiresAtUtc = tokenResult.ExpiresAtUtc
        });
    }

    [Authorize(Policy = AuthorizationPolicies.User)]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId is null)
        {
            return Unauthorized(new
            {
                message = "Не вдалося визначити поточного користувача."
            });
        }

        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return NotFound(new
            {
                message = "Користувача не знайдено."
            });
        }

        return Ok(new
        {
            id = user.Id,
            displayName = user.DisplayName,
            email = user.Email,
            emailConfirmed = user.EmailConfirmed
        });
    }


    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null || !user.EmailConfirmed)
        {
            return Ok(new
            {
                message = "Якщо акаунт із такою електронною поштою існує, інструкції для відновлення пароля будуть надіслані."
            });
        }

        var verification = await _emailVerificationService.CreateCodeAsync(
            user,
            EmailVerificationPurpose.PasswordReset
        );

        if (verification.Result == VerificationResult.ResendCooldown)
        {
            return Ok(new
            {
                message = "Якщо акаунт із такою електронною поштою існує, інструкції для відновлення пароля будуть надіслані."
            });
        }

        if (verification.Code is null)
        {
            _logger.LogError(
                "Failed to create a password reset code for user {UserId}. Result: {Result}",
                user.Id,
                verification.Result
            );

            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = "Не вдалося створити код відновлення пароля."
            });
        }

        try
        {
            await _emailSenderService.SendPasswordResetCodeAsync(
                user.Email!,
                user.DisplayName,
                verification.Code,
                cancellationToken
            );
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            _logger.LogError(
                exception,
                "Failed to send a password reset code to user {UserId}",
                user.Id
            );

            return StatusCode(StatusCodes.Status503ServiceUnavailable, new
            {
                message = "Не вдалося надіслати лист. Спробуйте пізніше."
            });
        }

        return Ok(new
        {
            message = "Якщо акаунт із такою електронною поштою існує, інструкції для відновлення пароля будуть надіслані."
        });
    }

    [HttpPost("verify-password-reset-code")]
    public async Task<IActionResult> VerifyPasswordResetCode(
        [FromBody] VerifyPasswordResetCodeRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email.Trim());

        if (user is null || !user.EmailConfirmed)
        {
            return BadRequest(new
            {
                message = "Неправильна електронна пошта або код."
            });
        }

        var result = await _emailVerificationService.VerifyCodeAsync(
            user,
            EmailVerificationPurpose.PasswordReset,
            request.Code
        );

        if (result != VerificationResult.Success)
        {
            var message = result switch
            {
                VerificationResult.InvalidCode =>
                    "Неправильний код відновлення пароля.",

                VerificationResult.Expired =>
                    "Термін дії коду завершився. Запросіть новий код.",

                VerificationResult.TooManyAttempts =>
                    "Перевищено кількість спроб. Запросіть новий код.",

                VerificationResult.NotFound =>
                    "Код відновлення не знайдено. Запросіть новий код.",

                _ => "Не вдалося перевірити код."
            };

            return BadRequest(new { message });
        }

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

        return Ok(new
        {
            message = "Код успішно підтверджено.",
            token = resetToken
        });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email.Trim());

        if (user is null || !user.EmailConfirmed)
        {
            return BadRequest(new
            {
                message = "Не вдалося відновити пароль."
            });
        }

        var result = await _userManager.ResetPasswordAsync(
            user,
            request.Token,
            request.NewPassword
        );

        if (!result.Succeeded)
        {
            var errors = result.Errors
                .Select(error => new
                {
                    Field = error.Code.StartsWith("Password")
                        ? "newPassword"
                        : "general",
                    error.Description
                })
                .GroupBy(error => error.Field)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.Description).ToArray()
                );

            return BadRequest(new { errors });
        }

        return Ok(new
        {
            message = "Пароль успішно змінено. Тепер ви можете увійти з новим паролем."
        });
    }

}
