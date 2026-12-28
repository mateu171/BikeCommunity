namespace BikeCommunity.Api.Modules.Moderation.Domain;

public class Complaint
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ReporterUserId { get; set; } = string.Empty;
    public string? TargetUserId { get; set; }
    public ComplaintTargetType TargetType { get; set; }
    public Guid? TargetEntityId { get; set; }
    public ComplaintReason Reason { get; set; }
    public string? Description { get; set; }
    public ComplaintStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
}
