namespace BikeCommunity.Api.Modules.Rides.Domain;

public class Ride
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string OrganizerId { get; set; } = string.Empty;
    public Guid? ClubId { get; set; }
    public Guid RouteId { get; set; }

    public DateTime ScheduledAtUtc { get; set; }

    public int? EstimatedDurationMinutes { get; set; }
    public int? MaxParticipants { get; set; }

    public RideStatus Status { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
