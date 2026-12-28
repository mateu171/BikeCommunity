using BikeCommunity.Api.Modules.Activities.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikeCommunity.Api.Modules.Activities.Infrastructure.Configurations;

public class TrackPointConfiguration : IEntityTypeConfiguration<TrackPoint>
{
    public void Configure(EntityTypeBuilder<TrackPoint> builder)
    {
        builder.HasKey(point => point.Id);

        builder.Property(point => point.TrackSegmentId)
            .IsRequired();

        builder.Property(point => point.Sequence)
            .IsRequired();

        builder.Property(point => point.Latitude)
            .IsRequired();

        builder.Property(point => point.Longitude)
            .IsRequired();

        builder.Property(point => point.RecordedAtUtc)
            .IsRequired();

        builder.HasOne<TrackSegment>()
            .WithMany()
            .HasForeignKey(point => point.TrackSegmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(point => new
        {
            point.TrackSegmentId,
            point.Sequence
        }).IsUnique();

        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_TrackPoints_Latitude",
                "\"Latitude\" >= -90 AND \"Latitude\" <= 90"
            );

            table.HasCheckConstraint(
                "CK_TrackPoints_Longitude",
                "\"Longitude\" >= -180 AND \"Longitude\" <= 180"
            );

            table.HasCheckConstraint(
                "CK_TrackPoints_AccuracyMeters",
                "\"AccuracyMeters\" IS NULL OR \"AccuracyMeters\" >= 0"
            );
        });
    }
}
