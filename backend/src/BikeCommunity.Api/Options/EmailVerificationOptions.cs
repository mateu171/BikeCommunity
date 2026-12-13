
namespace BikeCommunity.Api.Options;

public class EmailVerificationOptions
{
    public const string SectionName = "EmailVerification";

    public string CodeSecret { get; set; } = string.Empty;

    public int CodeLength { get; set; } = 6;

    public int CodeExpirationMinutes { get; set; } = 10;

    public int MaxFailedAttempts { get; set; } = 5;

    public int ResendCooldownSeconds { get; set; } = 60;
}
