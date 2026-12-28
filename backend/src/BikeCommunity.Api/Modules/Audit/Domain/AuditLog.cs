
namespace BikeCommunity.Api.Modules.Audit.Domain;

public class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string? UserId { get; set; }

    public string Action { get; set; } = string.Empty;

    public string? EntityType { get; set; }

    public string? EntityId { get; set; }

    public string? Details { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
