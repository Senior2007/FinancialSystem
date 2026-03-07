using LR1.Interfaces;
using LR1.Models;

namespace LR1.Services;

public class ManagerService : DomainServiceBase, IManagerService
{
    public ManagerService(IDataStore dataStore, ILoggerService loggerService, IUndoService undoService)
        : base(dataStore, loggerService, undoService)
    {
    }

    public IReadOnlyCollection<User> GetPendingClients(int managerId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        LogRead(manager, "MANAGER_VIEW_PENDING_CLIENTS", "Менеджер просмотрел ожидающих подтверждения клиентов.");

        return DataStore.Users
            .Where(item => item.Role == UserRole.Client && item.RegistrationStatus == RegistrationStatus.Pending)
            .OrderBy(item => item.Id)
            .ToList();
    }

    public void ApproveClientRegistration(int managerId, int clientId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        var client = GetRequiredUser(clientId, UserRole.Client);

        if (client.RegistrationStatus == RegistrationStatus.Approved)
        {
            throw new BusinessException("Клиент уже подтвержден.");
        }

        ExecuteUndoable(
            manager,
            "MANAGER_APPROVE_CLIENT",
            $"Менеджер подтвердил регистрацию клиента '{client.Login}'.",
            () => client.RegistrationStatus = RegistrationStatus.Approved);
    }

    public IReadOnlyCollection<Enterprise> GetEnterprises(int managerId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        LogRead(manager, "MANAGER_VIEW_ENTERPRISES", "Менеджер просмотрел предприятия и их сотрудников.");

        return DataStore.Enterprises
            .OrderBy(item => item.Id)
            .ToList();
    }

    public void AddClientToEnterprise(int managerId, int enterpriseId, int clientId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        var enterprise = GetRequiredEnterprise(enterpriseId);
        var client = GetRequiredUser(clientId, UserRole.Client);

        if (client.RegistrationStatus != RegistrationStatus.Approved)
        {
            throw new BusinessException("Добавить можно только подтвержденного клиента.");
        }

        if (enterprise.EmployeeClientIds.Contains(clientId))
        {
            throw new BusinessException("Клиент уже добавлен в это предприятие.");
        }

        ExecuteUndoable(
            manager,
            "MANAGER_ADD_CLIENT_TO_ENTERPRISE",
            $"Менеджер добавил клиента '{client.Login}' в предприятие '{enterprise.Name}'.",
            () => enterprise.EmployeeClientIds.Add(clientId));
    }

    public void RemoveClientFromEnterprise(int managerId, int enterpriseId, int clientId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        var enterprise = GetRequiredEnterprise(enterpriseId);
        var client = GetRequiredUser(clientId, UserRole.Client);

        if (!enterprise.EmployeeClientIds.Contains(clientId))
        {
            throw new BusinessException("Клиент не состоит в выбранном предприятии.");
        }

        ExecuteUndoable(
            manager,
            "MANAGER_REMOVE_CLIENT_FROM_ENTERPRISE",
            $"Менеджер удалил клиента '{client.Login}' из предприятия '{enterprise.Name}'.",
            () => enterprise.EmployeeClientIds.Remove(clientId));
    }

    public IReadOnlyCollection<SalaryProjectApplication> GetPendingSalaryApplications(int managerId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        LogRead(manager, "MANAGER_VIEW_SALARY_APPLICATIONS", "Менеджер просмотрел заявки на зарплатный проект.");

        return DataStore.SalaryApplications
            .Where(item => item.Status == SalaryApplicationStatus.Pending)
            .OrderBy(item => item.Id)
            .ToList();
    }

    public void ApproveSalaryProjectApplication(int managerId, int applicationId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        var application = DataStore.SalaryApplications.FirstOrDefault(item => item.Id == applicationId);
        if (application is null)
        {
            throw new BusinessException("Заявка не найдена.");
        }

        if (application.Status == SalaryApplicationStatus.Approved)
        {
            throw new BusinessException("Заявка уже подтверждена.");
        }

        var enterprise = GetRequiredEnterprise(application.EnterpriseId);
        if (!enterprise.EmployeeClientIds.Contains(application.ClientId))
        {
            throw new BusinessException("Клиент не состоит в предприятии, указанном в заявке.");
        }

        ExecuteUndoable(
            manager,
            "MANAGER_APPROVE_SALARY_APPLICATION",
            $"Менеджер подтвердил заявку #{application.Id} на зарплатный проект.",
            () => application.Status = SalaryApplicationStatus.Approved);
    }

    public IReadOnlyCollection<Account> GetAllAccounts(int managerId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        LogRead(manager, "MANAGER_VIEW_ALL_ACCOUNTS", "Менеджер просмотрел список счетов клиентов.");

        return DataStore.Accounts
            .OrderBy(item => item.Id)
            .ToList();
    }

    public void SetAccountBlocked(int managerId, int accountId, bool isBlocked)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        var account = GetRequiredAccount(accountId);

        ExecuteUndoable(
            manager,
            "MANAGER_SET_ACCOUNT_BLOCKED",
            $"Менеджер {(isBlocked ? "заблокировал" : "разблокировал")} счет #{accountId}.",
            () => account.IsBlocked = isBlocked);
    }

    public IReadOnlyCollection<Deposit> GetAllDeposits(int managerId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        LogRead(manager, "MANAGER_VIEW_ALL_DEPOSITS", "Менеджер просмотрел список вкладов клиентов.");

        return DataStore.Deposits
            .OrderBy(item => item.Id)
            .ToList();
    }

    public void SetDepositBlocked(int managerId, int depositId, bool isBlocked)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        var deposit = GetRequiredDeposit(depositId);

        ExecuteUndoable(
            manager,
            "MANAGER_SET_DEPOSIT_BLOCKED",
            $"Менеджер {(isBlocked ? "заблокировал" : "разблокировал")} вклад #{depositId}.",
            () => deposit.IsBlocked = isBlocked);
    }

    public IReadOnlyCollection<TransactionRecord> GetClientTransactions(int managerId, int clientId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        _ = GetRequiredUser(clientId, UserRole.Client);

        LogRead(manager, "MANAGER_VIEW_CLIENT_TRANSACTIONS", $"Менеджер просмотрел историю транзакций клиента #{clientId}.");

        return DataStore.Transactions
            .Where(item => item.ClientId == clientId)
            .OrderByDescending(item => item.CreatedAt)
            .ThenByDescending(item => item.Id)
            .ToList();
    }

    public IReadOnlyCollection<User> GetClients(int managerId)
    {
        var manager = GetRequiredUser(managerId, UserRole.Manager);
        LogRead(manager, "MANAGER_VIEW_CLIENTS", "Менеджер просмотрел список клиентов.");

        return DataStore.Users
            .Where(item => item.Role == UserRole.Client)
            .OrderBy(item => item.Id)
            .ToList();
    }
}
