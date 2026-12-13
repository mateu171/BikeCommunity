
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using BikeCommunity.Api.Options;

namespace BikeCommunity.Api.Services;

public class EmailVerificationCodeService
{
    private const int CodeLength = 6;
    private const int MinimumCodeValue = 100_000;
    private const int MaximumCodeValue = 1_000_000;

    private readonly byte[] _secretKey;

    public EmailVerificationCodeService(
        IOptions<EmailVerificationOptions> options)
    {
        _secretKey = Convert.FromBase64String(
            options.Value.CodeSecret
        );
    }

    public string GenerateCode()
    {
        return RandomNumberGenerator
            .GetInt32(MinimumCodeValue, MaximumCodeValue)
            .ToString();
    }

    public string ComputeHash(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        if (!IsValidCode(code))
        {
            throw new ArgumentException(
                "Verification code must contain exactly six digits.",
                nameof(code)
            );
        }

        var codeBytes = Encoding.UTF8.GetBytes(code);

        var hash = HMACSHA256.HashData(_secretKey, codeBytes);

        return Convert.ToBase64String(hash);
    }

    public bool VerifyCode(string code, string expectedHash)
    {
        if (!IsValidCode(code) || string.IsNullOrWhiteSpace(expectedHash))
        {
            return false;
        }

        byte[] expectedHashBytes;

        try
        {
            expectedHashBytes = Convert.FromBase64String(expectedHash);
        }
        catch (FormatException)
        {
            return false;
        }

        var actualHashBytes = HMACSHA256.HashData(
            _secretKey,
            Encoding.UTF8.GetBytes(code)
        );

        return CryptographicOperations.FixedTimeEquals(
            actualHashBytes,
            expectedHashBytes
        );
    }

    private static bool IsValidCode(string code)
    {
        return code.Length == CodeLength &&
               code.All(character => character is >= '0' and <= '9');
    }
}
