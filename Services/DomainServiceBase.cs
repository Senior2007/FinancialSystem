using LR1.Interfaces;
using LR1.Models;

namespace LR1.Services;

public abstract class DomainServiceBase
{
    protected DomainServiceBase(IDataStore dataStore, ILoggerService loggerService, IUndoService undoService)
    {
        DataStore = dataStore;
        LoggerService = loggerService;
        UndoService = undoService;
    }

    protected IDataStore DataStore { get; }

    protected ILoggerService LoggerService { get; }

    protected IUndoService UndoService { get; }

    protected static void EnsurePositiveAmount(decimal amount, string fieldName)
    {
        if (amount <= 0)
        {
            throw new BusinessException($"Поле '{fieldName}' должно быть больше 0.");
        }
    }

    protected User GetRequiredUser(int userId, UserRole role)
    {
        var user = DataStore.Users.FirstOrDefault(item => item.Id == userId && item.Role == role);
        if (user is null)
        {
            throw new BusinessException($"Пользователь с ролью '{role}' не найден.");
        }

        return user;
    }

    protected Bank GetRequiredBank(int bankId)
    {
        var bank = DataStore.Banks.FirstOrDefault(item => item.Id == bankId);
        if (bank is null)
        {
            throw new BusinessException("Банк с указанным ID не найден.");
        }

        return bank;
    }

    protected Account GetRequiredAccount(int accountId)
    {
        var account = DataStore.Accounts.FirstOrDefault(item => item.Id == accountId);
        if (account is null)
        {
            throw new BusinessException("Счет с указанным ID не найден.");
        }

        return account;
    }

    protected Deposit GetRequiredDeposit(int depositId)
    {
        var deposit = DataStore.Deposits.FirstOrDefault(item => item.Id == depositId);
        if (deposit is null)
        {
            throw new BusinessException("Вклад с указанным ID не найден.");
        }

        return deposit;
    }

    protected Enterprise GetRequiredEnterprise(int enterpriseId)
    {
        var enterprise = DataStore.Enterprises.FirstOrDefault(item => item.Id == enterpriseId);
        if (enterprise is null)
        {
            throw new BusinessException("Предприятие с указанным ID не найдено.");
        }

        return enterprise;
    }

    protected void ExecuteUndoable(User actor, string actionCode, string description, Action action)
    {
        // Общий шаблон изменений: snapshot -> бизнес-операция -> лог -> регистрация Undo.
        var snapshotBefore = DataStore.CreateSnapshot();
        action();
        var log = LoggerService.Log(actor, actionCode, description, canUndo: true);
        UndoService.RegisterUndo(log, snapshotBefore);
    }

    protected void LogRead(User actor, string actionCode, string description)
    {
        LoggerService.Log(actor, actionCode, description);
    }
}
