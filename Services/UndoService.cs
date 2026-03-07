using LR1.Interfaces;
using LR1.Models;

namespace LR1.Services;

public class UndoService : IUndoService
{
    private readonly IDataStore _dataStore;
    private readonly List<UndoRecord> _undoRecords = new();

    public UndoService(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public void RegisterUndo(LogEntry logEntry, DataSnapshot snapshotBefore)
    {
        if (!logEntry.CanUndo || logEntry.ActorRole is null)
        {
            return;
        }

        if (logEntry.ActorRole is not (UserRole.Client or UserRole.Manager))
        {
            return;
        }

        _undoRecords.Add(new UndoRecord
        {
            LogId = logEntry.Id,
            ActorRole = logEntry.ActorRole.Value,
            Description = logEntry.Description,
            SnapshotBefore = snapshotBefore.Clone(),
            CreatedAt = logEntry.CreatedAt
        });
    }

    public IReadOnlyCollection<UndoRecord> GetUndoRecords()
    {
        return _undoRecords
            .OrderByDescending(item => item.LogId)
            .ToList();
    }

    public void UndoByLogId(int logId)
    {
        var record = _undoRecords.FirstOrDefault(item => item.LogId == logId);
        if (record is null)
        {
            throw new BusinessException("Действие для отмены не найдено.");
        }

        // Rollback в состояние до выбранного действия.
        _dataStore.RestoreSnapshot(record.SnapshotBefore);

        // После rollback все более новые действия считаются отмененными.
        _undoRecords.RemoveAll(item => item.LogId >= logId);
    }
}
