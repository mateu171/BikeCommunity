using BikeCommunity.Api.Modules.Clubs.Domain;
using BikeCommunity.Api.Modules.Users.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route = BikeCommunity.Api.Modules.Routes.Domain.Route;

namespace BikeCommunity.Api.Modules.Routes.Infrastructure.Configurations;

public class RouteConfiguration : IEntityTypeConfiguration<Route>
{
    public void Configure(EntityTypeBuilder<Route> builder)
    {
        builder.HasKey(route => route.Id);

        builder.Property(route => route.Name)
            .IsRequired();

        builder.Property(route => route.Description);

        builder.Property(route => route.Visibility)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(route => route.DistanceMeters)
            .IsRequired();

        builder.Property(route => route.ElevationGainMeters)
            .IsRequired();

        builder.Property(route => route.ElevationLossMeters)
            .IsRequired();

        builder.Property(route => route.EstimatedDurationMinutes)
            .IsRequired();

        builder.Property(route => route.IsArchived)
            .HasDefaultValue(false)
            .IsRequired();

        builder.Property(route => route.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<Club>()
            .WithMany()
            .HasForeignKey(route => route.ClubId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(route => route.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.ToTable(table =>
            table.HasCheckConstraint(
                "CK_Routes_Visibility_ClubId",
                "(\"Visibility\" = 'Public' AND \"ClubId\" IS NULL) OR " +
                "(\"Visibility\" = 'Club' AND \"ClubId\" IS NOT NULL)"
            )
        );
    }
}
