using BikeCommunity.Api.Modules.Leaderboards.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikeCommunity.Api.Modules.Leaderboards.Infrastructure.Configurations;

public class LeaderboardPeriodConfiguration : IEntityTypeConfiguration<LeaderboardPeriod>
{
    public void Configure(EntityTypeBuilder<LeaderboardPeriod> builder)
    {
        builder.ToTable("LeaderboardPeriods");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(x => x.StartAtUtc)
            .IsRequired();

        builder.Property(x => x.EndAtUtc)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasMany<LeaderboardEntry>()
            .WithOne()
            .HasForeignKey(x => x.LeaderboardPeriodId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.Type, x.StartAtUtc, x.EndAtUtc });
    }
}
