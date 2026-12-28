using BikeCommunity.Api.Modules.Activities.Domain;
using BikeCommunity.Api.Modules.Routes.Domain;
using BikeCommunity.Api.Modules.Users.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route = BikeCommunity.Api.Modules.Routes.Domain.Route;

namespace BikeCommunity.Api.Modules.Activities.Infrastructure.Configurations;

public class ActivityConfiguration : IEntityTypeConfiguration<Activity>
{
    public void Configure(EntityTypeBuilder<Activity> builder)
    {
        builder.HasKey(activity => activity.Id);

        builder.Property(activity => activity.UserId)
            .IsRequired();

        builder.Property(activity => activity.Name);

        builder.Property(activity => activity.Description);

        builder.Property(activity => activity.Source)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(activity => activity.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(activity => activity.StartedAtUtc)
            .IsRequired();

        builder.Property(activity => activity.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(activity => activity.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Route>()
            .WithMany()
            .HasForeignKey(activity => activity.RouteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(activity => activity.UserId);
        builder.HasIndex(activity => activity.RouteId);
    }
}
