using LR1.Interfaces;
using LR1.Models;

namespace LR1.Services;

public class AppInitializer : IAppInitializer
{
    private readonly IDataStore _dataStore;
    private readonly ILoggerService _loggerService;

    public AppInitializer(IDataStore dataStore, ILoggerService loggerService)
    {
        _dataStore = dataStore;
        _loggerService = loggerService;
    }

    public void Seed()
    {
        if (_dataStore.Users.Count > 0)
        {
            return;
        }

        var manager = AddUser("Менеджер системы", "manager", "manager123", UserRole.Manager, RegistrationStatus.Approved);
        var admin = AddUser("Администратор системы", "admin", "admin123", UserRole.Administrator, RegistrationStatus.Approved);

        var clientIvan = AddUser("Иван Иванов", "ivan", "1234", UserRole.Client, RegistrationStatus.Approved);
        var clientMaria = AddUser("Мария Петрова", "maria", "1234", UserRole.Client, RegistrationStatus.Approved);
        _ = AddUser("Павел Смирнов", "pavel", "1234", UserRole.Client, RegistrationStatus.Pending);

        var bank1 = AddBank("Альфа Банк");
        var bank2 = AddBank("БелФинБанк");
        var bank3 = AddBank("Новый Капитал");

        var enterprise1 = AddEnterprise("ООО ТехПром");
        var enterprise2 = AddEnterprise("ЗАО Логистика Плюс");

        enterprise1.EmployeeClientIds.Add(clientIvan.Id);
        enterprise2.EmployeeClientIds.Add(clientMaria.Id);

        _dataStore.Accounts.Add(new Account
        {
            Id = _dataStore.GenerateAccountId(),
            ClientId = clientIvan.Id,
            BankId = bank1.Id,
            Balance = 1500m,
            IsBlocked = false
        });

        _dataStore.Accounts.Add(new Account
        {
            Id = _dataStore.GenerateAccountId(),
            ClientId = clientMaria.Id,
            BankId = bank2.Id,
            Balance = 2300m,
            IsBlocked = false
        });

        _dataStore.Deposits.Add(new Deposit
        {
            Id = _dataStore.GenerateDepositId(),
            ClientId = clientIvan.Id,
            BankId = bank3.Id,
            Balance = 5000m,
            InterestRate = 5.5m,
            IsBlocked = false
        });

        _dataStore.Deposits.Add(new Deposit
        {
            Id = _dataStore.GenerateDepositId(),
            ClientId = clientMaria.Id,
            BankId = bank1.Id,
            Balance = 3200m,
            InterestRate = 6.2m,
            IsBlocked = false
        });

        _loggerService.Log(
            manager,
            "SYSTEM_SEED",
            "Система инициализирована демонстрационными данными.");

        _loggerService.Log(
            admin,
            "SYSTEM_READY",
            "Созданы учетные записи менеджера, администратора и клиентов.");
    }

    private User AddUser(string fullName, string login, string password, UserRole role, RegistrationStatus status)
    {
        var user = new User
        {
            Id = _dataStore.GenerateUserId(),
            FullName = fullName,
            Login = login,
            Password = password,
            Role = role,
            RegistrationStatus = status
        };

        _dataStore.Users.Add(user);
        return user;
    }

    private Bank AddBank(string name)
    {
        var bank = new Bank
        {
            Id = _dataStore.GenerateBankId(),
            Name = name
        };

        _dataStore.Banks.Add(bank);
        return bank;
    }

    private Enterprise AddEnterprise(string name)
    {
        var enterprise = new Enterprise
        {
            Id = _dataStore.GenerateEnterpriseId(),
            Name = name
        };

        _dataStore.Enterprises.Add(enterprise);
        return enterprise;
    }
}
