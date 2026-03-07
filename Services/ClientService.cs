using LR1.Interfaces;
using LR1.Models;

namespace LR1.Services;

public class ClientService : DomainServiceBase, IClientService
{
    public ClientService(IDataStore dataStore, ILoggerService loggerService, IUndoService undoService)
        : base(dataStore, loggerService, undoService)
    {
    }

    public IReadOnlyCollection<Bank> GetBanks(int clientId)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        LogRead(client, "CLIENT_VIEW_BANKS", "Клиент просмотрел список банков.");
        return DataStore.Banks.OrderBy(item => item.Id).ToList();
    }

    public IReadOnlyCollection<Account> GetClientAccounts(int clientId)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        LogRead(client, "CLIENT_VIEW_ACCOUNTS", "Клиент просмотрел список счетов.");
        return DataStore.Accounts
            .Where(item => item.ClientId == clientId)
            .OrderBy(item => item.Id)
            .ToList();
    }

    public IReadOnlyCollection<Deposit> GetClientDeposits(int clientId)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        LogRead(client, "CLIENT_VIEW_DEPOSITS", "Клиент просмотрел список вкладов.");
        return DataStore.Deposits
            .Where(item => item.ClientId == clientId)
            .OrderBy(item => item.Id)
            .ToList();
    }

    public Account OpenAccount(int clientId, int bankId, decimal initialBalance)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        if (initialBalance < 0)
        {
            throw new BusinessException("Начальный баланс счета не может быть отрицательным.");
        }

        _ = GetRequiredBank(bankId);

        var account = new Account
        {
            Id = DataStore.GenerateAccountId(),
            ClientId = clientId,
            BankId = bankId,
            Balance = initialBalance,
            IsBlocked = false
        };

        ExecuteUndoable(
            client,
            "CLIENT_OPEN_ACCOUNT",
            $"Клиент открыл счет #{account.Id} в банке #{bankId}.",
            () => DataStore.Accounts.Add(account));

        return account;
    }

    public void CloseAccount(int clientId, int accountId)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        var account = GetOwnAccount(clientId, accountId);

        if (account.Balance != 0)
        {
            throw new BusinessException("Закрыть счет можно только с нулевым балансом.");
        }

        ExecuteUndoable(
            client,
            "CLIENT_CLOSE_ACCOUNT",
            $"Клиент закрыл счет #{accountId}.",
            () => DataStore.Accounts.Remove(account));
    }

    public Deposit OpenDeposit(int clientId, int bankId, decimal initialAmount, decimal interestRate)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        EnsurePositiveAmount(initialAmount, "Начальная сумма вклада");
        EnsurePositiveAmount(interestRate, "Процентная ставка");

        _ = GetRequiredBank(bankId);

        var deposit = new Deposit
        {
            Id = DataStore.GenerateDepositId(),
            ClientId = clientId,
            BankId = bankId,
            Balance = initialAmount,
            InterestRate = interestRate,
            IsBlocked = false
        };

        ExecuteUndoable(
            client,
            "CLIENT_OPEN_DEPOSIT",
            $"Клиент открыл вклад #{deposit.Id} в банке #{bankId}.",
            () => DataStore.Deposits.Add(deposit));

        return deposit;
    }

    public void CloseDeposit(int clientId, int depositId)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        var deposit = GetOwnDeposit(clientId, depositId);

        if (deposit.Balance != 0)
        {
            throw new BusinessException("Закрыть вклад можно только с нулевым балансом.");
        }

        ExecuteUndoable(
            client,
            "CLIENT_CLOSE_DEPOSIT",
            $"Клиент закрыл вклад #{depositId}.",
            () => DataStore.Deposits.Remove(deposit));
    }

    public void Transfer(int clientId, ProductType sourceType, int sourceId, ProductType destinationType, int destinationId, decimal amount)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        EnsurePositiveAmount(amount, "Сумма перевода");

        if (sourceType == destinationType && sourceId == destinationId)
        {
            throw new BusinessException("Источник и получатель перевода совпадают.");
        }

        var sourceLabel = GetProductLabel(clientId, sourceType, sourceId, out var sourceBalance, out var sourceIsBlocked);
        if (sourceIsBlocked)
        {
            throw new BusinessException("Источник перевода заблокирован менеджером.");
        }

        if (sourceBalance < amount)
        {
            throw new BusinessException("Недостаточно средств для перевода.");
        }

        var destinationLabel = GetProductLabel(clientId, destinationType, destinationId, out _, out _);

        ExecuteUndoable(
            client,
            "CLIENT_TRANSFER",
            $"Клиент перевел {amount:F2} с {sourceLabel} на {destinationLabel}.",
            () =>
            {
                Debit(clientId, sourceType, sourceId, amount);
                Credit(clientId, destinationType, destinationId, amount);

                AddTransaction(
                    clientId,
                    sourceLabel,
                    destinationLabel,
                    amount,
                    "Внутренний перевод клиента");
            });
    }

    public void AccrueDeposit(int clientId, int depositId)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        var deposit = GetOwnDeposit(clientId, depositId);

        if (deposit.Balance <= 0)
        {
            throw new BusinessException("Начисление возможно только при положительном балансе вклада.");
        }

        var accruedAmount = Math.Round(deposit.Balance * deposit.InterestRate / 100m, 2, MidpointRounding.AwayFromZero);
        if (accruedAmount <= 0)
        {
            throw new BusinessException("Сумма начисления равна 0. Проверьте ставку и баланс вклада.");
        }

        ExecuteUndoable(
            client,
            "CLIENT_ACCRUE_DEPOSIT",
            $"Клиент начислил {accruedAmount:F2} процентов на вклад #{depositId}.",
            () =>
            {
                deposit.Balance += accruedAmount;

                AddTransaction(
                    clientId,
                    "Начисление процентов",
                    FormatDepositLabel(deposit),
                    accruedAmount,
                    "Накопление по вкладу");
            });
    }

    public IReadOnlyCollection<TransactionRecord> GetTransactions(int clientId)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        LogRead(client, "CLIENT_VIEW_TRANSACTIONS", "Клиент просмотрел историю транзакций.");

        return DataStore.Transactions
            .Where(item => item.ClientId == clientId)
            .OrderByDescending(item => item.CreatedAt)
            .ThenByDescending(item => item.Id)
            .ToList();
    }

    public IReadOnlyCollection<Enterprise> GetAvailableEnterprises(int clientId)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        LogRead(client, "CLIENT_VIEW_ENTERPRISES", "Клиент просмотрел доступные предприятия.");

        return DataStore.Enterprises
            .Where(item => item.EmployeeClientIds.Contains(clientId))
            .OrderBy(item => item.Id)
            .ToList();
    }

    public SalaryProjectApplication SubmitSalaryProjectApplication(int clientId, int enterpriseId, decimal salaryAmount)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        EnsurePositiveAmount(salaryAmount, "Размер зарплаты");

        var enterprise = GetRequiredEnterprise(enterpriseId);
        if (!enterprise.EmployeeClientIds.Contains(clientId))
        {
            throw new BusinessException("Клиент не является сотрудником выбранного предприятия.");
        }

        var hasActiveApplication = DataStore.SalaryApplications.Any(item =>
            item.ClientId == clientId
            && item.EnterpriseId == enterpriseId
            && item.Status is SalaryApplicationStatus.Pending or SalaryApplicationStatus.Approved);

        if (hasActiveApplication)
        {
            throw new BusinessException("По выбранному предприятию уже есть активная заявка.");
        }

        var application = new SalaryProjectApplication
        {
            Id = DataStore.GenerateSalaryApplicationId(),
            ClientId = clientId,
            EnterpriseId = enterpriseId,
            SalaryAmount = salaryAmount,
            Status = SalaryApplicationStatus.Pending
        };

        ExecuteUndoable(
            client,
            "CLIENT_SALARY_APPLICATION_CREATE",
            $"Клиент подал заявку #{application.Id} на зарплатный проект предприятия '{enterprise.Name}'.",
            () => DataStore.SalaryApplications.Add(application));

        return application;
    }

    public IReadOnlyCollection<SalaryProjectApplication> GetSalaryApplications(int clientId)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);
        LogRead(client, "CLIENT_VIEW_SALARY_APPLICATIONS", "Клиент просмотрел свои заявки на зарплатный проект.");

        return DataStore.SalaryApplications
            .Where(item => item.ClientId == clientId)
            .OrderByDescending(item => item.Id)
            .ToList();
    }

    public void ReceiveSalary(int clientId, int salaryApplicationId, int destinationAccountId)
    {
        var client = GetRequiredUser(clientId, UserRole.Client);

        var application = DataStore.SalaryApplications.FirstOrDefault(item =>
            item.Id == salaryApplicationId
            && item.ClientId == clientId);

        if (application is null)
        {
            throw new BusinessException("Заявка на зарплатный проект не найдена.");
        }

        if (application.Status != SalaryApplicationStatus.Approved)
        {
            throw new BusinessException("Заявка не подтверждена менеджером.");
        }

        var enterprise = GetRequiredEnterprise(application.EnterpriseId);
        if (!enterprise.EmployeeClientIds.Contains(clientId))
        {
            throw new BusinessException("Клиент больше не является сотрудником предприятия.");
        }

        var destinationAccount = GetOwnAccount(clientId, destinationAccountId);
        EnsurePositiveAmount(application.SalaryAmount, "Сумма зарплаты");

        ExecuteUndoable(
            client,
            "CLIENT_RECEIVE_SALARY",
            $"Клиент получил зарплату {application.SalaryAmount:F2} по заявке #{application.Id} на счет #{destinationAccountId}.",
            () =>
            {
                destinationAccount.Balance += application.SalaryAmount;

                AddTransaction(
                    clientId,
                    $"Предприятие {enterprise.Name}",
                    FormatAccountLabel(destinationAccount),
                    application.SalaryAmount,
                    "Получение зарплаты");
            });
    }

    private Account GetOwnAccount(int clientId, int accountId)
    {
        var account = GetRequiredAccount(accountId);
        if (account.ClientId != clientId)
        {
            throw new BusinessException("Счет не принадлежит клиенту.");
        }

        return account;
    }

    private Deposit GetOwnDeposit(int clientId, int depositId)
    {
        var deposit = GetRequiredDeposit(depositId);
        if (deposit.ClientId != clientId)
        {
            throw new BusinessException("Вклад не принадлежит клиенту.");
        }

        return deposit;
    }

    private string GetProductLabel(int clientId, ProductType type, int id, out decimal balance, out bool isBlocked)
    {
        if (type == ProductType.Account)
        {
            var account = GetOwnAccount(clientId, id);
            balance = account.Balance;
            isBlocked = account.IsBlocked;
            return FormatAccountLabel(account);
        }

        var deposit = GetOwnDeposit(clientId, id);
        balance = deposit.Balance;
        isBlocked = deposit.IsBlocked;
        return FormatDepositLabel(deposit);
    }

    private void Debit(int clientId, ProductType sourceType, int sourceId, decimal amount)
    {
        if (sourceType == ProductType.Account)
        {
            var account = GetOwnAccount(clientId, sourceId);
            account.Balance -= amount;
            return;
        }

        var deposit = GetOwnDeposit(clientId, sourceId);
        deposit.Balance -= amount;
    }

    private void Credit(int clientId, ProductType destinationType, int destinationId, decimal amount)
    {
        if (destinationType == ProductType.Account)
        {
            var account = GetOwnAccount(clientId, destinationId);
            account.Balance += amount;
            return;
        }

        var deposit = GetOwnDeposit(clientId, destinationId);
        deposit.Balance += amount;
    }

    private string FormatAccountLabel(Account account)
    {
        return $"Счет #{account.Id} (банк #{account.BankId})";
    }

    private string FormatDepositLabel(Deposit deposit)
    {
        return $"Вклад #{deposit.Id} (банк #{deposit.BankId})";
    }

    private void AddTransaction(int clientId, string from, string to, decimal amount, string description)
    {
        DataStore.Transactions.Add(new TransactionRecord
        {
            Id = DataStore.GenerateTransactionId(),
            ClientId = clientId,
            From = from,
            To = to,
            Amount = amount,
            CreatedAt = DateTime.Now,
            Description = description
        });
    }
}
