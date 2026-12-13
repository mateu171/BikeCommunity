
using BikeCommunity.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BikeCommunity.Api.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<EmailVerificationCode> EmailVerificationCodes
        => Set<EmailVerificationCode>();

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options
    ) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<EmailVerificationCode>(entity =>
        {
            entity.HasKey(code => code.Id);

            entity.Property(code => code.CodeHash)
                .HasMaxLength(44)
                .IsRequired();

            entity.Property(code => code.Purpose)
                .HasConversion<string>()
                .HasMaxLength(32)
                .IsRequired();

            entity.Property(code => code.UserId)
                .IsRequired();

            entity.HasOne(code => code.User)
                .WithMany()
                .HasForeignKey(code => code.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(code => new
            {
                code.UserId,
                code.Purpose,
                code.CreatedAtUtc
            });
        });
    }
}
