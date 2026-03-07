using LR1.Models;

namespace LR1.Interfaces;

public interface IAdminService
{
    IReadOnlyCollection<LogEntry> GetAllLogs(int adminId);

    IReadOnlyCollection<UndoRecord> GetUndoableActions(int adminId);

    void UndoAction(int adminId, int logId);
}
