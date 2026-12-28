namespace BikeCommunity.Api.Modules.Routes.Domain;

public class RouteWaypoint
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid RouteId { get; set; }

    public string? Name { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }

    public int Sequence { get; set; }
}
