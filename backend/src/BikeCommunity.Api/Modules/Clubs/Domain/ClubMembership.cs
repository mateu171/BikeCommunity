namespace BikeCommunity.Api.Modules.Clubs.Domain;

public class ClubMembership
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ClubId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public ClubMembershipRole Role { get; set; }

    public ClubMembershipStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? JoinedAtUtc { get; set; }
}
