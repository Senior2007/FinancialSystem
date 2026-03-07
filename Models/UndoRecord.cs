namespace LR1.Models;

public class UndoRecord
{
    public int LogId { get; set; }

    public UserRole ActorRole { get; set; }

    public string Description { get; set; } = string.Empty;

    public DataSnapshot SnapshotBefore { get; set; } = new();

    public DateTime CreatedAt { get; set; }
}
