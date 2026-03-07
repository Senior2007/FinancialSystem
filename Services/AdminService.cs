using LR1.Interfaces;
using LR1.Models;

namespace LR1.Services;

public class AdminService : DomainServiceBase, IAdminService
{
    public AdminService(IDataStore dataStore, ILoggerService loggerService, IUndoService undoService)
        : base(dataStore, loggerService, undoService)
    {
    }

    public IReadOnlyCollection<LogEntry> GetAllLogs(int adminId)
    {
        var admin = GetRequiredUser(adminId, UserRole.Administrator);
        LogRead(admin, "ADMIN_VIEW_LOGS", "Администратор просмотрел логи.");

        return DataStore.Logs
            .OrderByDescending(item => item.Id)
            .ToList();
    }

    public IReadOnlyCollection<UndoRecord> GetUndoableActions(int adminId)
    {
        var admin = GetRequiredUser(adminId, UserRole.Administrator);
        LogRead(admin, "ADMIN_VIEW_UNDOABLE", "Администратор просмотрел список действий для Undo.");

        return UndoService.GetUndoRecords();
    }

    public void UndoAction(int adminId, int logId)
    {
        _ = GetRequiredUser(adminId, UserRole.Administrator);

        UndoService.UndoByLogId(logId);

        var adminAfterRollback = GetRequiredUser(adminId, UserRole.Administrator);
        LoggerService.Log(
            adminAfterRollback,
            "ADMIN_UNDO_ACTION",
            $"Администратор выполнил rollback до состояния перед действием с logId={logId}.");
    }
}
