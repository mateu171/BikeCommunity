namespace BikeCommunity.Api.Modules.Activities.Domain;

public class TrackSegment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ActivityId { get; set; }

    public int Sequence { get; set; }

    public DateTime StartedAtUtc { get; set; }
    public DateTime? FinishedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
