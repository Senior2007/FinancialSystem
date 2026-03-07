using LR1.Models;

namespace LR1.Interfaces;

public interface IManagerService
{
    IReadOnlyCollection<User> GetPendingClients(int managerId);

    void ApproveClientRegistration(int managerId, int clientId);

    IReadOnlyCollection<Enterprise> GetEnterprises(int managerId);

    void AddClientToEnterprise(int managerId, int enterpriseId, int clientId);

    void RemoveClientFromEnterprise(int managerId, int enterpriseId, int clientId);

    IReadOnlyCollection<SalaryProjectApplication> GetPendingSalaryApplications(int managerId);

    void ApproveSalaryProjectApplication(int managerId, int applicationId);

    IReadOnlyCollection<Account> GetAllAccounts(int managerId);

    void SetAccountBlocked(int managerId, int accountId, bool isBlocked);

    IReadOnlyCollection<Deposit> GetAllDeposits(int managerId);

    void SetDepositBlocked(int managerId, int depositId, bool isBlocked);

    IReadOnlyCollection<TransactionRecord> GetClientTransactions(int managerId, int clientId);

    IReadOnlyCollection<User> GetClients(int managerId);
}
