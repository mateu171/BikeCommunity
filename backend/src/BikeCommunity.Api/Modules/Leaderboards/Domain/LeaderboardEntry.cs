namespace BikeCommunity.Api.Modules.Leaderboards.Domain;

public class LeaderboardEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid LeaderboardPeriodId { get; set; }
    public string? UserId { get; set; }
    public Guid? ClubId { get; set; }
    public string? ClubName { get; set; }
    public double TotalDistanceMeters { get; set; }
    public double TotalElevationGainMeters { get; set; }
    public int TotalActivities { get; set; }
    public int Rank { get; set; }
    public DateTime CalculatedAtUtc { get; set; }
}
