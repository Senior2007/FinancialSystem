namespace LR1.Models;

public class DataSnapshot
{
    public List<User> Users { get; set; } = new();

    public List<Bank> Banks { get; set; } = new();

    public List<Account> Accounts { get; set; } = new();

    public List<Deposit> Deposits { get; set; } = new();

    public List<Enterprise> Enterprises { get; set; } = new();

    public List<SalaryProjectApplication> SalaryApplications { get; set; } = new();

    public List<TransactionRecord> Transactions { get; set; } = new();

    public List<LogEntry> Logs { get; set; } = new();

    public int NextUserId { get; set; }

    public int NextBankId { get; set; }

    public int NextAccountId { get; set; }

    public int NextDepositId { get; set; }

    public int NextEnterpriseId { get; set; }

    public int NextSalaryApplicationId { get; set; }

    public int NextTransactionId { get; set; }

    public int NextLogId { get; set; }

    public DataSnapshot Clone()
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
            NextUserId = NextUserId,
            NextBankId = NextBankId,
            NextAccountId = NextAccountId,
            NextDepositId = NextDepositId,
            NextEnterpriseId = NextEnterpriseId,
            NextSalaryApplicationId = NextSalaryApplicationId,
            NextTransactionId = NextTransactionId,
            NextLogId = NextLogId
        };
    }
}
