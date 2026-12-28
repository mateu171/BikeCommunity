using BikeCommunity.Api.Modules.Notifications.Domain;
using BikeCommunity.Api.Modules.Moderation.Domain;
using BikeCommunity.Api.Modules.Partners.Domain;
using BikeCommunity.Api.Modules.Leaderboards.Domain;
using BikeCommunity.Api.Modules.Activities.Domain;
using BikeCommunity.Api.Modules.Audit.Domain;
using BikeCommunity.Api.Modules.Clubs.Domain;
using BikeCommunity.Api.Modules.Rides.Domain;
using BikeCommunity.Api.Modules.Routes.Domain;
using BikeCommunity.Api.Modules.Users.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BikeCommunity.Api.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<EmailVerificationCode> EmailVerificationCodes
        => Set<EmailVerificationCode>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Modules.Routes.Domain.Route> Routes => Set<Modules.Routes.Domain.Route>();

    public DbSet<RouteGeometry> RouteGeometries => Set<RouteGeometry>();

    public DbSet<RouteWaypoint> RouteWaypoints => Set<RouteWaypoint>();

    public DbSet<RouteReview> RouteReviews => Set<RouteReview>();

    public DbSet<ClubMembership> ClubMemberships => Set<ClubMembership>();

    public DbSet<Activity> Activities => Set<Activity>();

    public DbSet<TrackSegment> TrackSegments => Set<TrackSegment>();

    public DbSet<TrackPoint> TrackPoints => Set<TrackPoint>();

    public DbSet<ActivityStats> ActivityStats => Set<ActivityStats>();

    public DbSet<Ride> Rides => Set<Ride>();

    public DbSet<RideRegistration> RideRegistrations
        => Set<RideRegistration>();

    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options
    ) : base(options)
    {
    }
    public DbSet<LeaderboardPeriod> LeaderboardPeriods
        => Set<LeaderboardPeriod>();

    public DbSet<LeaderboardEntry> LeaderboardEntries
        => Set<LeaderboardEntry>();
    public DbSet<Partner> Partners => Set<Partner>();

    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<Complaint> Complaints => Set<Complaint>();

    public DbSet<ModerationAction> ModerationActions
        => Set<ModerationAction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}




