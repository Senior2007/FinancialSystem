using LR1.Models;

namespace LR1.Interfaces;

public interface IDataStore
{
    List<User> Users { get; }

    List<Bank> Banks { get; }

    List<Account> Accounts { get; }

    List<Deposit> Deposits { get; }

    List<Enterprise> Enterprises { get; }

    List<SalaryProjectApplication> SalaryApplications { get; }

    List<TransactionRecord> Transactions { get; }

    List<LogEntry> Logs { get; }

    int GenerateUserId();

    int GenerateBankId();

    int GenerateAccountId();

    int GenerateDepositId();

    int GenerateEnterpriseId();

    int GenerateSalaryApplicationId();

    int GenerateTransactionId();

    int GenerateLogId();

    DataSnapshot CreateSnapshot();

    void RestoreSnapshot(DataSnapshot snapshot);
}
