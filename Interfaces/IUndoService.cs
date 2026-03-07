using LR1.Models;

namespace LR1.Interfaces;

public interface IUndoService
{
    void RegisterUndo(LogEntry logEntry, DataSnapshot snapshotBefore);

    IReadOnlyCollection<UndoRecord> GetUndoRecords();

    void UndoByLogId(int logId);
}
