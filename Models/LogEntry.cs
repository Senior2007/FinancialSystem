namespace LR1.Models;

public class LogEntry
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }

    public string ActionCode { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int? ActorId { get; set; }

    public string ActorLogin { get; set; } = "system";

    public UserRole? ActorRole { get; set; }

    public bool CanUndo { get; set; }

    public LogEntry Clone()
    {
        return new LogEntry
        {
            Id = Id,
            CreatedAt = CreatedAt,
            ActionCode = ActionCode,
            Description = Description,
            ActorId = ActorId,
            ActorLogin = ActorLogin,
            ActorRole = ActorRole,
            CanUndo = CanUndo
        };
    }
}
