using BikeCommunity.Api.Modules.Clubs.Domain;
using BikeCommunity.Api.Modules.Leaderboards.Domain;
using BikeCommunity.Api.Modules.Users.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikeCommunity.Api.Modules.Leaderboards.Infrastructure.Configurations;

public class LeaderboardEntryConfiguration : IEntityTypeConfiguration<LeaderboardEntry>
{
    public void Configure(EntityTypeBuilder<LeaderboardEntry> builder)
    {
        builder.ToTable("LeaderboardEntries", table =>
        {
            table.HasCheckConstraint(
                "CK_LeaderboardEntries_ExactlyOneTarget",
                "(\"UserId\" IS NOT NULL AND \"ClubId\" IS NULL AND \"ClubName\" IS NULL) OR (\"UserId\" IS NULL AND \"ClubName\" IS NOT NULL)"
            );
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ClubName)
            .HasMaxLength(50);

        builder.Property(x => x.TotalDistanceMeters)
            .IsRequired();

        builder.Property(x => x.TotalElevationGainMeters)
            .IsRequired();

        builder.Property(x => x.TotalActivities)
            .IsRequired();

        builder.Property(x => x.Rank)
            .IsRequired();

        builder.Property(x => x.CalculatedAtUtc)
            .IsRequired();

        builder.HasOne<LeaderboardPeriod>()
            .WithMany()
            .HasForeignKey(x => x.LeaderboardPeriodId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Club>()
            .WithMany()
            .HasForeignKey(x => x.ClubId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.LeaderboardPeriodId, x.UserId })
            .IsUnique();

        builder.HasIndex(x => new { x.LeaderboardPeriodId, x.ClubId })
            .IsUnique();

        builder.HasIndex(x => x.Rank);
    }
}
