namespace BikeCommunity.Api.Modules.Rides.Domain;

public class RideRegistration
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid RideId { get; set; }
    public string UserId { get; set; } = string.Empty;

    public RideRegistrationStatus Status { get; set; }

    public DateTime RegisteredAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
