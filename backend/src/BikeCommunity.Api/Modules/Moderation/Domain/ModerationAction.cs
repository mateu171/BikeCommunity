namespace BikeCommunity.Api.Modules.Moderation.Domain;

public class ModerationAction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid? ComplaintId { get; set; }
    public string ModeratorUserId { get; set; } = string.Empty;
    public string? TargetUserId { get; set; }
    public ModerationActionType ActionType { get; set; }
    public string TargetType { get; set; } = string.Empty;
    public Guid? TargetEntityId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
