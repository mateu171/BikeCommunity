using BikeCommunity.Api.Modules.Rides.Domain;
using BikeCommunity.Api.Modules.Users.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikeCommunity.Api.Modules.Rides.Infrastructure.Configurations;

public class RideRegistrationConfiguration
    : IEntityTypeConfiguration<RideRegistration>
{
    public void Configure(EntityTypeBuilder<RideRegistration> builder)
    {
        builder.HasKey(registration => registration.Id);

        builder.Property(registration => registration.RideId)
            .IsRequired();

        builder.Property(registration => registration.UserId)
            .IsRequired();

        builder.Property(registration => registration.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(registration => registration.RegisteredAtUtc)
            .IsRequired();

        builder.HasOne<Ride>()
            .WithMany()
            .HasForeignKey(registration => registration.RideId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(registration => registration.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(registration => new
        {
            registration.RideId,
            registration.UserId
        }).IsUnique();

        builder.HasIndex(registration => registration.UserId);
        builder.HasIndex(registration => registration.Status);
    }
}
