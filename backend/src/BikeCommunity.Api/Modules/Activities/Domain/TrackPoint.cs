namespace BikeCommunity.Api.Modules.Activities.Domain;

public class TrackPoint
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid TrackSegmentId { get; set; }

    public int Sequence { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public double? ElevationMeters { get; set; }

    public DateTime RecordedAtUtc { get; set; }

    public double? AccuracyMeters { get; set; }
}
