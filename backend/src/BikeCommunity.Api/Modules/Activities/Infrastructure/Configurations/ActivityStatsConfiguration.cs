using BikeCommunity.Api.Modules.Activities.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikeCommunity.Api.Modules.Activities.Infrastructure.Configurations;

public class ActivityStatsConfiguration : IEntityTypeConfiguration<ActivityStats>
{
    public void Configure(EntityTypeBuilder<ActivityStats> builder)
    {
        builder.HasKey(stats => stats.ActivityId);

        builder.Property(stats => stats.DistanceMeters)
            .IsRequired();

        builder.Property(stats => stats.MovingTimeSeconds)
            .IsRequired();

        builder.Property(stats => stats.AverageSpeedMetersPerSecond)
            .IsRequired();

        builder.Property(stats => stats.MaxSpeedMetersPerSecond)
            .IsRequired();

        builder.Property(stats => stats.ElevationGainMeters)
            .IsRequired();

        builder.Property(stats => stats.ElevationLossMeters)
            .IsRequired();

        builder.Property(stats => stats.CalculatedAtUtc)
            .IsRequired();

        builder.HasOne<Activity>()
            .WithOne()
            .HasForeignKey<ActivityStats>(stats => stats.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
