using BikeCommunity.Api.Modules.Routes.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route = BikeCommunity.Api.Modules.Routes.Domain.Route;

namespace BikeCommunity.Api.Modules.Routes.Infrastructure.Configurations;

public class RouteWaypointConfiguration
    : IEntityTypeConfiguration<RouteWaypoint>
{
    public void Configure(EntityTypeBuilder<RouteWaypoint> builder)
    {
        builder.HasKey(waypoint => waypoint.Id);

        builder.Property(waypoint => waypoint.Name);

        builder.Property(waypoint => waypoint.Latitude)
            .IsRequired();

        builder.Property(waypoint => waypoint.Longitude)
            .IsRequired();

        builder.Property(waypoint => waypoint.Sequence)
            .IsRequired();

        builder.HasOne<Route>()
            .WithMany()
            .HasForeignKey(waypoint => waypoint.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(waypoint => new
        {
            waypoint.RouteId,
            waypoint.Sequence
        }).IsUnique();
    }
}
