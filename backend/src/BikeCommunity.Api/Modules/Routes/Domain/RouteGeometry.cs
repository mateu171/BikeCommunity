using NetTopologySuite.Geometries;

namespace BikeCommunity.Api.Modules.Routes.Domain;

public class RouteGeometry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid RouteId { get; set; }

    public LineString Geometry { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }
}
