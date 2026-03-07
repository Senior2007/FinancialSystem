using LR1.Models;

namespace LR1.Interfaces;

public interface IClientService
{
    IReadOnlyCollection<Bank> GetBanks(int clientId);

    IReadOnlyCollection<Account> GetClientAccounts(int clientId);

    IReadOnlyCollection<Deposit> GetClientDeposits(int clientId);

    Account OpenAccount(int clientId, int bankId, decimal initialBalance);

    void CloseAccount(int clientId, int accountId);

    Deposit OpenDeposit(int clientId, int bankId, decimal initialAmount, decimal interestRate);

    void CloseDeposit(int clientId, int depositId);

    void Transfer(int clientId, ProductType sourceType, int sourceId, ProductType destinationType, int destinationId, decimal amount);

    void AccrueDeposit(int clientId, int depositId);

    IReadOnlyCollection<TransactionRecord> GetTransactions(int clientId);

    IReadOnlyCollection<Enterprise> GetAvailableEnterprises(int clientId);

    SalaryProjectApplication SubmitSalaryProjectApplication(int clientId, int enterpriseId, decimal salaryAmount);

    IReadOnlyCollection<SalaryProjectApplication> GetSalaryApplications(int clientId);

    void ReceiveSalary(int clientId, int salaryApplicationId, int destinationAccountId);
}
