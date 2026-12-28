using BikeCommunity.Api.Modules.Moderation.Domain;
using BikeCommunity.Api.Modules.Users.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BikeCommunity.Api.Modules.Moderation.Infrastructure.Configurations;

public class ModerationActionConfiguration : IEntityTypeConfiguration<ModerationAction>
{
    public void Configure(EntityTypeBuilder<ModerationAction> builder)
    {
        builder.ToTable("ModerationActions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ModeratorUserId)
            .IsRequired();

        builder.Property(x => x.ActionType)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.TargetType)
            .IsRequired();

        builder.Property(x => x.Reason)
            .IsRequired();

        builder.Property(x => x.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<Complaint>()
            .WithMany()
            .HasForeignKey(x => x.ComplaintId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.ModeratorUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.TargetUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ComplaintId);
        builder.HasIndex(x => x.ModeratorUserId);
        builder.HasIndex(x => x.TargetUserId);
        builder.HasIndex(x => x.ActionType);
        builder.HasIndex(x => x.CreatedAtUtc);
    }
}
