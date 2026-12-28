namespace BikeCommunity.Api.Modules.Leaderboards.Domain;

public class LeaderboardPeriod
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public LeaderboardPeriodType Type { get; set; }
    public DateTime StartAtUtc { get; set; }
    public DateTime EndAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
