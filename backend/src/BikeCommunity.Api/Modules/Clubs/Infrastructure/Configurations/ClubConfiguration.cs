using BikeCommunity.Api.Modules.Clubs.Domain;
using BikeCommunity.Api.Modules.Users.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikeCommunity.Api.Modules.Clubs.Infrastructure.Configurations;

public class ClubConfiguration : IEntityTypeConfiguration<Club>
{
    public void Configure(EntityTypeBuilder<Club> builder)
    {
        builder.HasKey(club => club.Id);

        builder.Property(club => club.Name)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(club => club.Description);

        builder.Property(club => club.LogoUrl)
            .HasMaxLength(500);

        builder.Property(club => club.City)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(club => club.CreatedByUserId);

        builder.Property(club => club.CreatedAtUtc)
            .IsRequired();

        builder.Property(club => club.IsActive)
            .HasDefaultValue(true)
            .IsRequired();

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(club => club.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(club => club.CreatedByUserId)
            .IsUnique()
            .HasFilter("\"CreatedByUserId\" IS NOT NULL");
    }
}
