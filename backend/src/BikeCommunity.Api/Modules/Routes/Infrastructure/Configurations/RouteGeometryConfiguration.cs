using BikeCommunity.Api.Modules.Routes.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route = BikeCommunity.Api.Modules.Routes.Domain.Route;

namespace BikeCommunity.Api.Modules.Routes.Infrastructure.Configurations;

public class RouteGeometryConfiguration
    : IEntityTypeConfiguration<RouteGeometry>
{
    public void Configure(EntityTypeBuilder<RouteGeometry> builder)
    {
        builder.HasKey(geometry => geometry.Id);

        builder.Property(geometry => geometry.Geometry)
            .HasColumnType("geometry(LineStringZ,4326)")
            .IsRequired();

        builder.Property(geometry => geometry.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<Route>()
            .WithOne()
            .HasForeignKey<RouteGeometry>(geometry => geometry.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(geometry => geometry.RouteId)
            .IsUnique();
    }
}
