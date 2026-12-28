namespace BikeCommunity.Api.Modules.Routes.Domain;

public class RouteReview
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid RouteId { get; set; }
    public string UserId { get; set; } = string.Empty;

    public int Rating { get; set; }
    public string? Comment { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
