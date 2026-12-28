using BikeCommunity.Api.Modules.Routes.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Route = BikeCommunity.Api.Modules.Routes.Domain.Route;

namespace BikeCommunity.Api.Modules.Routes.Infrastructure.Configurations;

public class RouteReviewConfiguration
    : IEntityTypeConfiguration<RouteReview>
{
    public void Configure(EntityTypeBuilder<RouteReview> builder)
    {
        builder.HasKey(review => review.Id);

        builder.Property(review => review.UserId)
            .IsRequired();

        builder.Property(review => review.Rating)
            .IsRequired();

        builder.Property(review => review.Comment);

        builder.Property(review => review.CreatedAtUtc)
            .IsRequired();

        builder.HasOne<Route>()
            .WithMany()
            .HasForeignKey(review => review.RouteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(review => new
        {
            review.RouteId,
            review.UserId
        }).IsUnique();

        builder.ToTable(table =>
            table.HasCheckConstraint(
                "CK_RouteReviews_Rating",
                "\"Rating\" >= 1 AND \"Rating\" <= 5"
            )
        );
    }
}
