using BikeCommunity.Api.Enums;

namespace BikeCommunity.Api.Modules.Users.Domain;

public class EmailVerificationCode
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string UserId { get; set; } = string.Empty;

    public ApplicationUser User { get; set; } = null!;

    public string CodeHash { get; set; } = string.Empty;

    public EmailVerificationPurpose Purpose { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public int FailedAttempts { get; set; }

    public DateTime? UsedAtUtc { get; set; }
}
