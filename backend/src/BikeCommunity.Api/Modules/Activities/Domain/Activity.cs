namespace BikeCommunity.Api.Modules.Activities.Domain;

public class Activity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string UserId { get; set; } = string.Empty;
    public Guid? RouteId { get; set; }

    public string? Name { get; set; }
    public string? Description { get; set; }

    public ActivitySource Source { get; set; }
    public ActivityStatus Status { get; set; }

    public DateTime StartedAtUtc { get; set; }
    public DateTime? FinishedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
