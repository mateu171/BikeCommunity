namespace BikeCommunity.Api.Modules.Routes.Domain;

public class Route
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public string? CreatedByUserId { get; set; }
    public Guid? ClubId { get; set; }

    public RouteVisibility Visibility { get; set; }

    public double DistanceMeters { get; set; }
    public double ElevationGainMeters { get; set; }
    public double ElevationLossMeters { get; set; }
    public int EstimatedDurationMinutes { get; set; }

    public bool IsArchived { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
