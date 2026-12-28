namespace BikeCommunity.Api.Modules.Activities.Domain;

public class ActivityStats
{
    public Guid ActivityId { get; set; }

    public double DistanceMeters { get; set; }
    public int MovingTimeSeconds { get; set; }

    public double AverageSpeedMetersPerSecond { get; set; }
    public double MaxSpeedMetersPerSecond { get; set; }

    public double ElevationGainMeters { get; set; }
    public double ElevationLossMeters { get; set; }

    public double? MinElevationMeters { get; set; }
    public double? MaxElevationMeters { get; set; }

    public DateTime CalculatedAtUtc { get; set; }
}
