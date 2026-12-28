using BikeCommunity.Api.Modules.Clubs.Domain;
using BikeCommunity.Api.Modules.Rides.Domain;
using BikeCommunity.Api.Modules.Routes.Domain;
using BikeCommunity.Api.Modules.Users.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route = BikeCommunity.Api.Modules.Routes.Domain.Route;

namespace BikeCommunity.Api.Modules.Rides.Infrastructure.Configurations;

public class RideConfiguration : IEntityTypeConfiguration<Ride>
{
    public void Configure(EntityTypeBuilder<Ride> builder)
    {
        builder.HasKey(ride => ride.Id);

        builder.Property(ride => ride.Title)
            .IsRequired();

        builder.Property(ride => ride.Description);

        builder.Property(ride => ride.OrganizerId)
            .IsRequired();

        builder.Property(ride => ride.ScheduledAtUtc)
            .IsRequired();

        builder.Property(ride => ride.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(ride => ride.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(ride => ride.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Club>()
            .WithMany()
            .HasForeignKey(ride => ride.ClubId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<Route>()
            .WithMany()
            .HasForeignKey(ride => ride.RouteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(ride => ride.OrganizerId);
        builder.HasIndex(ride => ride.ClubId);
        builder.HasIndex(ride => ride.RouteId);
        builder.HasIndex(ride => ride.ScheduledAtUtc);
        builder.HasIndex(ride => ride.Status);
    }
}
