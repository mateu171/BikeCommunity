using BikeCommunity.Api.Modules.Clubs.Domain;
using BikeCommunity.Api.Modules.Users.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikeCommunity.Api.Modules.Clubs.Infrastructure.Configurations;

public class ClubMembershipConfiguration
    : IEntityTypeConfiguration<ClubMembership>
{
    public void Configure(EntityTypeBuilder<ClubMembership> builder)
    {
        builder.HasKey(membership => membership.Id);

        builder.Property(membership => membership.ClubId)
            .IsRequired();

        builder.Property(membership => membership.UserId)
            .IsRequired();

        builder.Property(membership => membership.Role)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(membership => membership.Status)
            .HasConversion<string>()
            .HasMaxLength(16)
            .IsRequired();

        builder.Property(membership => membership.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<Club>()
            .WithMany()
            .HasForeignKey(membership => membership.ClubId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(membership => membership.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(membership => new
        {
            membership.ClubId,
            membership.UserId
        })
        .IsUnique();

        builder.HasIndex(membership => membership.UserId);

        builder.HasIndex(membership => membership.ClubId)
            .IsUnique()
            .HasFilter("\"Role\" = 'Owner' AND \"Status\" = 'Active'");
    }
}
