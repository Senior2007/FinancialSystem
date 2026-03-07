using LR1.Interfaces;
using LR1.Models;

namespace LR1.Services;

// Единое in-memory хранилище приложения с поддержкой снимков состояния.
public class InMemoryDataStore : IDataStore
{
    private int _nextUserId = 1;
    private int _nextBankId = 1;
    private int _nextAccountId = 1;
    private int _nextDepositId = 1;
    private int _nextEnterpriseId = 1;
    private int _nextSalaryApplicationId = 1;
    private int _nextTransactionId = 1;
    private int _nextLogId = 1;

    public List<User> Users { get; } = new();

    public List<Bank> Banks { get; } = new();

    public List<Account> Accounts { get; } = new();

    public List<Deposit> Deposits { get; } = new();

    public List<Enterprise> Enterprises { get; } = new();

    public List<SalaryProjectApplication> SalaryApplications { get; } = new();

    public List<TransactionRecord> Transactions { get; } = new();

    public List<LogEntry> Logs { get; } = new();

    public int GenerateUserId() => _nextUserId++;

    public int GenerateBankId() => _nextBankId++;

    public int GenerateAccountId() => _nextAccountId++;

    public int GenerateDepositId() => _nextDepositId++;

    public int GenerateEnterpriseId() => _nextEnterpriseId++;

    public int GenerateSalaryApplicationId() => _nextSalaryApplicationId++;

    public int GenerateTransactionId() => _nextTransactionId++;

    public int GenerateLogId() => _nextLogId++;

    public DataSnapshot CreateSnapshot()
    {
        return new DataSnapshot
        {
            Users = Users.Select(item => item.Clone()).ToList(),
            Banks = Banks.Select(item => item.Clone()).ToList(),
            Accounts = Accounts.Select(item => item.Clone()).ToList(),
            Deposits = Deposits.Select(item => item.Clone()).ToList(),
            Enterprises = Enterprises.Select(item => item.Clone()).ToList(),
            SalaryApplications = SalaryApplications.Select(item => item.Clone()).ToList(),
            Transactions = Transactions.Select(item => item.Clone()).ToList(),
            Logs = Logs.Select(item => item.Clone()).ToList(),
            NextUserId = _nextUserId,
            NextBankId = _nextBankId,
            NextAccountId = _nextAccountId,
            NextDepositId = _nextDepositId,
            NextEnterpriseId = _nextEnterpriseId,
            NextSalaryApplicationId = _nextSalaryApplicationId,
            NextTransactionId = _nextTransactionId,
            NextLogId = _nextLogId
        };
    }

    public void RestoreSnapshot(DataSnapshot snapshot)
    {
        Users.Clear();
        Users.AddRange(snapshot.Users.Select(item => item.Clone()));

        Banks.Clear();
        Banks.AddRange(snapshot.Banks.Select(item => item.Clone()));

        Accounts.Clear();
        Accounts.AddRange(snapshot.Accounts.Select(item => item.Clone()));

        Deposits.Clear();
        Deposits.AddRange(snapshot.Deposits.Select(item => item.Clone()));

        Enterprises.Clear();
        Enterprises.AddRange(snapshot.Enterprises.Select(item => item.Clone()));

        SalaryApplications.Clear();
        SalaryApplications.AddRange(snapshot.SalaryApplications.Select(item => item.Clone()));

        Transactions.Clear();
        Transactions.AddRange(snapshot.Transactions.Select(item => item.Clone()));

        Logs.Clear();
        Logs.AddRange(snapshot.Logs.Select(item => item.Clone()));

        _nextUserId = snapshot.NextUserId;
        _nextBankId = snapshot.NextBankId;
        _nextAccountId = snapshot.NextAccountId;
        _nextDepositId = snapshot.NextDepositId;
        _nextEnterpriseId = snapshot.NextEnterpriseId;
        _nextSalaryApplicationId = snapshot.NextSalaryApplicationId;
        _nextTransactionId = snapshot.NextTransactionId;
        _nextLogId = snapshot.NextLogId;
    }
}
