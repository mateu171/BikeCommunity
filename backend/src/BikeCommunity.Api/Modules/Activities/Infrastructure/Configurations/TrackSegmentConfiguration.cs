using BikeCommunity.Api.Modules.Activities.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikeCommunity.Api.Modules.Activities.Infrastructure.Configurations;

public class TrackSegmentConfiguration : IEntityTypeConfiguration<TrackSegment>
{
    public void Configure(EntityTypeBuilder<TrackSegment> builder)
    {
        builder.HasKey(segment => segment.Id);

        builder.Property(segment => segment.ActivityId)
            .IsRequired();

        builder.Property(segment => segment.Sequence)
            .IsRequired();

        builder.Property(segment => segment.StartedAtUtc)
            .IsRequired();

        builder.Property(segment => segment.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<Activity>()
            .WithMany()
            .HasForeignKey(segment => segment.ActivityId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(segment => new
        {
            segment.ActivityId,
            segment.Sequence
        }).IsUnique();
    }
}
