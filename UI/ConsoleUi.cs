using LR1.Interfaces;
using LR1.Models;
using Spectre.Console;

namespace LR1.UI;

// UI-слой: отвечает только за взаимодействие с пользователем,
// а бизнес-операции делегирует сервисам через интерфейсы.
public class ConsoleUi : IConsoleUi
{
    private readonly IAuthService _authService;
    private readonly IClientService _clientService;
    private readonly IManagerService _managerService;
    private readonly IAdminService _adminService;
    private readonly IExceptionHandler _exceptionHandler;
    private readonly IDataStore _dataStore;

    public ConsoleUi(
        IAuthService authService,
        IClientService clientService,
        IManagerService managerService,
        IAdminService adminService,
        IExceptionHandler exceptionHandler,
        IDataStore dataStore)
    {
        _authService = authService;
        _clientService = clientService;
        _managerService = managerService;
        _adminService = adminService;
        _exceptionHandler = exceptionHandler;
        _dataStore = dataStore;
    }

    public void Run()
    {
        while (true)
        {
            AnsiConsole.Clear();
            DrawHeader();

            var action = PromptMenu(
                "Главное меню",
                "Войти",
                "Регистрация клиента",
                "Выход");

            if (action == "Выход")
            {
                AnsiConsole.MarkupLine("[green]Работа приложения завершена.[/]");
                return;
            }

            if (action == "Регистрация клиента")
            {
                _exceptionHandler.Run(RegisterClient);
                Pause();
                continue;
            }

            _exceptionHandler.Run(LoginAndOpenRoleMenu);
            Pause();
        }
    }

    private void RegisterClient()
    {
        AnsiConsole.MarkupLine("[yellow]Регистрация клиента[/]");

        var fullName = AskRequiredString("ФИО клиента");
        var login = AskRequiredString("Логин");
        var password = AskPassword();

        var client = _authService.RegisterClient(fullName, login, password);

        AnsiConsole.MarkupLine($"[green]Клиент '{Markup.Escape(client.Login)}' зарегистрирован. Ожидается подтверждение менеджера.[/]");
    }

    private void LoginAndOpenRoleMenu()
    {
        AnsiConsole.MarkupLine("[yellow]Вход в систему[/]");

        var login = AskRequiredString("Логин");
        var password = AskPassword();

        var user = _authService.Authenticate(login, password);

        switch (user.Role)
        {
            case UserRole.Client:
                RunClientMenu(user);
                break;
            case UserRole.Manager:
                RunManagerMenu(user);
                break;
            case UserRole.Administrator:
                RunAdminMenu(user);
                break;
            default:
                throw new InvalidOperationException("Неизвестная роль пользователя.");
        }
    }

    private void RunClientMenu(User client)
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Panel($"Клиент: [green]{Markup.Escape(client.FullName)}[/] ([blue]{Markup.Escape(client.Login)}[/])")
                .Border(BoxBorder.Rounded));

            var action = PromptMenu(
                "Меню клиента",
                "Мои счета и вклады",
                "Просмотр банков",
                "Открыть счет",
                "Закрыть счет",
                "Открыть вклад",
                "Закрыть вклад",
                "Перевод между счетами и вкладами",
                "Накопление по вкладу",
                "История транзакций",
                "Доступные предприятия",
                "Подать заявку на зарплатный проект",
                "Мои заявки на зарплатный проект",
                "Получить зарплату",
                "Выйти в главное меню");

            if (action == "Выйти в главное меню")
            {
                return;
            }

            _exceptionHandler.Run(() => ExecuteClientAction(client.Id, action));
            Pause();
        }
    }

    private void ExecuteClientAction(int clientId, string action)
    {
        switch (action)
        {
            case "Мои счета и вклады":
                ShowClientProducts(clientId);
                break;
            case "Просмотр банков":
                ShowBanks(clientId);
                break;
            case "Открыть счет":
                ShowBanks(clientId);
                var bankIdForAccount = AskInt("ID банка");
                var accountBalance = AskDecimal("Начальный баланс (может быть 0)");
                var account = _clientService.OpenAccount(clientId, bankIdForAccount, accountBalance);
                AnsiConsole.MarkupLine($"[green]Счет #{account.Id} успешно открыт.[/]");
                break;
            case "Закрыть счет":
                ShowClientAccounts(clientId);
                var accountIdToClose = AskInt("ID счета");
                _clientService.CloseAccount(clientId, accountIdToClose);
                AnsiConsole.MarkupLine("[green]Счет закрыт.[/]");
                break;
            case "Открыть вклад":
                ShowBanks(clientId);
                var bankIdForDeposit = AskInt("ID банка");
                var initialAmount = AskPositiveDecimal("Начальная сумма вклада");
                var rate = AskPositiveDecimal("Процентная ставка (например 5.5)");
                var deposit = _clientService.OpenDeposit(clientId, bankIdForDeposit, initialAmount, rate);
                AnsiConsole.MarkupLine($"[green]Вклад #{deposit.Id} успешно открыт.[/]");
                break;
            case "Закрыть вклад":
                ShowClientDeposits(clientId);
                var depositIdToClose = AskInt("ID вклада");
                _clientService.CloseDeposit(clientId, depositIdToClose);
                AnsiConsole.MarkupLine("[green]Вклад закрыт.[/]");
                break;
            case "Перевод между счетами и вкладами":
                ShowClientProducts(clientId);
                var sourceType = AskProductType("Выберите тип источника");
                var sourceId = AskInt("ID источника");
                var destinationType = AskProductType("Выберите тип получателя");
                var destinationId = AskInt("ID получателя");
                var transferAmount = AskPositiveDecimal("Сумма перевода");

                _clientService.Transfer(clientId, sourceType, sourceId, destinationType, destinationId, transferAmount);
                AnsiConsole.MarkupLine("[green]Перевод выполнен.[/]");
                break;
            case "Накопление по вкладу":
                ShowClientDeposits(clientId);
                var depositIdToAccrue = AskInt("ID вклада");
                _clientService.AccrueDeposit(clientId, depositIdToAccrue);
                AnsiConsole.MarkupLine("[green]Начисление выполнено.[/]");
                break;
            case "История транзакций":
                ShowClientTransactions(clientId);
                break;
            case "Доступные предприятия":
                ShowAvailableEnterprises(clientId);
                break;
            case "Подать заявку на зарплатный проект":
                ShowAvailableEnterprises(clientId);
                var enterpriseId = AskInt("ID предприятия");
                var salaryAmount = AskPositiveDecimal("Размер зарплаты");
                var application = _clientService.SubmitSalaryProjectApplication(clientId, enterpriseId, salaryAmount);
                AnsiConsole.MarkupLine($"[green]Заявка #{application.Id} отправлена менеджеру.[/]");
                break;
            case "Мои заявки на зарплатный проект":
                ShowSalaryApplications(clientId);
                break;
            case "Получить зарплату":
                ShowSalaryApplications(clientId);
                ShowClientAccounts(clientId);
                var applicationId = AskInt("ID одобренной заявки");
                var destinationAccountId = AskInt("ID счета для зачисления");
                _clientService.ReceiveSalary(clientId, applicationId, destinationAccountId);
                AnsiConsole.MarkupLine("[green]Зарплата успешно зачислена.[/]");
                break;
            default:
                throw new InvalidOperationException("Неизвестный пункт меню клиента.");
        }
    }

    private void RunManagerMenu(User manager)
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Panel($"Менеджер: [green]{Markup.Escape(manager.FullName)}[/] ([blue]{Markup.Escape(manager.Login)}[/])")
                .Border(BoxBorder.Rounded));

            var action = PromptMenu(
                "Меню менеджера",
                "Ожидающие подтверждения клиенты",
                "Подтвердить регистрацию клиента",
                "Предприятия и сотрудники",
                "Добавить клиента в предприятие",
                "Удалить клиента из предприятия",
                "Заявки на зарплатный проект",
                "Подтвердить заявку на зарплатный проект",
                "Счета клиентов (блокировка/разблокировка)",
                "Вклады клиентов (блокировка/разблокировка)",
                "История транзакций клиента",
                "Выйти в главное меню");

            if (action == "Выйти в главное меню")
            {
                return;
            }

            _exceptionHandler.Run(() => ExecuteManagerAction(manager.Id, action));
            Pause();
        }
    }

    private void ExecuteManagerAction(int managerId, string action)
    {
        switch (action)
        {
            case "Ожидающие подтверждения клиенты":
                ShowPendingClients(managerId);
                break;
            case "Подтвердить регистрацию клиента":
                ShowPendingClients(managerId);
                var clientIdToApprove = AskInt("ID клиента");
                _managerService.ApproveClientRegistration(managerId, clientIdToApprove);
                AnsiConsole.MarkupLine("[green]Регистрация клиента подтверждена.[/]");
                break;
            case "Предприятия и сотрудники":
                ShowEnterprisesWithEmployees(managerId);
                break;
            case "Добавить клиента в предприятие":
                ShowEnterprisesWithEmployees(managerId);
                ShowClients(managerId);
                var enterpriseIdToAdd = AskInt("ID предприятия");
                var clientIdToAdd = AskInt("ID клиента");
                _managerService.AddClientToEnterprise(managerId, enterpriseIdToAdd, clientIdToAdd);
                AnsiConsole.MarkupLine("[green]Клиент добавлен в предприятие.[/]");
                break;
            case "Удалить клиента из предприятия":
                ShowEnterprisesWithEmployees(managerId);
                ShowClients(managerId);
                var enterpriseIdToRemove = AskInt("ID предприятия");
                var clientIdToRemove = AskInt("ID клиента");
                _managerService.RemoveClientFromEnterprise(managerId, enterpriseIdToRemove, clientIdToRemove);
                AnsiConsole.MarkupLine("[green]Клиент удален из предприятия.[/]");
                break;
            case "Заявки на зарплатный проект":
                ShowPendingSalaryApplications(managerId);
                break;
            case "Подтвердить заявку на зарплатный проект":
                ShowPendingSalaryApplications(managerId);
                var applicationIdToApprove = AskInt("ID заявки");
                _managerService.ApproveSalaryProjectApplication(managerId, applicationIdToApprove);
                AnsiConsole.MarkupLine("[green]Заявка подтверждена.[/]");
                break;
            case "Счета клиентов (блокировка/разблокировка)":
                ShowAllAccounts(managerId);
                var accountId = AskInt("ID счета");
                var shouldBlockAccount = AskBooleanChoice("Действие", "Заблокировать", "Разблокировать");
                _managerService.SetAccountBlocked(managerId, accountId, shouldBlockAccount);
                AnsiConsole.MarkupLine($"[green]Счет {(shouldBlockAccount ? "заблокирован" : "разблокирован")}.[/]");
                break;
            case "Вклады клиентов (блокировка/разблокировка)":
                ShowAllDeposits(managerId);
                var depositId = AskInt("ID вклада");
                var shouldBlockDeposit = AskBooleanChoice("Действие", "Заблокировать", "Разблокировать");
                _managerService.SetDepositBlocked(managerId, depositId, shouldBlockDeposit);
                AnsiConsole.MarkupLine($"[green]Вклад {(shouldBlockDeposit ? "заблокирован" : "разблокирован")}.[/]");
                break;
            case "История транзакций клиента":
                ShowClients(managerId);
                var clientIdForHistory = AskInt("ID клиента");
                ShowClientTransactionsForManager(managerId, clientIdForHistory);
                break;
            default:
                throw new InvalidOperationException("Неизвестный пункт меню менеджера.");
        }
    }

    private void RunAdminMenu(User admin)
    {
        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new Panel($"Администратор: [green]{Markup.Escape(admin.FullName)}[/] ([blue]{Markup.Escape(admin.Login)}[/])")
                .Border(BoxBorder.Rounded));

            var action = PromptMenu(
                "Меню администратора",
                "Все логи",
                "Undo действие клиента/менеджера",
                "Выйти в главное меню");

            if (action == "Выйти в главное меню")
            {
                return;
            }

            _exceptionHandler.Run(() => ExecuteAdminAction(admin.Id, action));
            Pause();
        }
    }

    private void ExecuteAdminAction(int adminId, string action)
    {
        switch (action)
        {
            case "Все логи":
                ShowAllLogs(adminId);
                break;
            case "Undo действие клиента/менеджера":
                ShowUndoableActions(adminId);
                var logId = AskInt("logId действия для rollback");
                _adminService.UndoAction(adminId, logId);
                AnsiConsole.MarkupLine("[green]Rollback выполнен.[/]");
                break;
            default:
                throw new InvalidOperationException("Неизвестный пункт меню администратора.");
        }
    }

    private void ShowBanks(int clientId)
    {
        var banks = _clientService.GetBanks(clientId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Название");

        foreach (var bank in banks)
        {
            table.AddRow(bank.Id.ToString(), Markup.Escape(bank.Name));
        }

        AnsiConsole.Write(table);
    }

    private void ShowClientAccounts(int clientId)
    {
        var accounts = _clientService.GetClientAccounts(clientId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Банк");
        table.AddColumn("Баланс");
        table.AddColumn("Статус");

        foreach (var account in accounts)
        {
            table.AddRow(
                account.Id.ToString(),
                Markup.Escape(GetBankName(account.BankId)),
                account.Balance.ToString("F2"),
                account.IsBlocked ? "[red]Заблокирован[/]" : "[green]Активен[/]");
        }

        AnsiConsole.Write(table);
    }

    private void ShowClientDeposits(int clientId)
    {
        var deposits = _clientService.GetClientDeposits(clientId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Банк");
        table.AddColumn("Баланс");
        table.AddColumn("Ставка %");
        table.AddColumn("Статус");

        foreach (var deposit in deposits)
        {
            table.AddRow(
                deposit.Id.ToString(),
                Markup.Escape(GetBankName(deposit.BankId)),
                deposit.Balance.ToString("F2"),
                deposit.InterestRate.ToString("F2"),
                deposit.IsBlocked ? "[red]Заблокирован[/]" : "[green]Активен[/]");
        }

        AnsiConsole.Write(table);
    }

    private void ShowClientProducts(int clientId)
    {
        AnsiConsole.MarkupLine("[yellow]Счета клиента[/]");
        ShowClientAccounts(clientId);

        AnsiConsole.MarkupLine("[yellow]Вклады клиента[/]");
        ShowClientDeposits(clientId);
    }

    private void ShowClientTransactions(int clientId)
    {
        var transactions = _clientService.GetTransactions(clientId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Дата");
        table.AddColumn("Откуда");
        table.AddColumn("Куда");
        table.AddColumn("Сумма");
        table.AddColumn("Описание");

        foreach (var transaction in transactions)
        {
            table.AddRow(
                transaction.Id.ToString(),
                transaction.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                Markup.Escape(transaction.From),
                Markup.Escape(transaction.To),
                transaction.Amount.ToString("F2"),
                Markup.Escape(transaction.Description));
        }

        AnsiConsole.Write(table);
    }

    private void ShowAvailableEnterprises(int clientId)
    {
        var enterprises = _clientService.GetAvailableEnterprises(clientId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Предприятие");

        foreach (var enterprise in enterprises)
        {
            table.AddRow(enterprise.Id.ToString(), Markup.Escape(enterprise.Name));
        }

        AnsiConsole.Write(table);
    }

    private void ShowSalaryApplications(int clientId)
    {
        var applications = _clientService.GetSalaryApplications(clientId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Предприятие");
        table.AddColumn("Сумма");
        table.AddColumn("Статус");

        foreach (var application in applications)
        {
            table.AddRow(
                application.Id.ToString(),
                Markup.Escape(GetEnterpriseName(application.EnterpriseId)),
                application.SalaryAmount.ToString("F2"),
                application.Status == SalaryApplicationStatus.Approved ? "[green]Approved[/]" : "[yellow]Pending[/]");
        }

        AnsiConsole.Write(table);
    }

    private void ShowPendingClients(int managerId)
    {
        var clients = _managerService.GetPendingClients(managerId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("ФИО");
        table.AddColumn("Логин");

        foreach (var client in clients)
        {
            table.AddRow(client.Id.ToString(), Markup.Escape(client.FullName), Markup.Escape(client.Login));
        }

        AnsiConsole.Write(table);
    }

    private void ShowClients(int managerId)
    {
        var clients = _managerService.GetClients(managerId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("ФИО");
        table.AddColumn("Логин");
        table.AddColumn("Статус регистрации");

        foreach (var client in clients)
        {
            table.AddRow(
                client.Id.ToString(),
                Markup.Escape(client.FullName),
                Markup.Escape(client.Login),
                client.RegistrationStatus == RegistrationStatus.Approved ? "Approved" : "Pending");
        }

        AnsiConsole.Write(table);
    }

    private void ShowEnterprisesWithEmployees(int managerId)
    {
        var enterprises = _managerService.GetEnterprises(managerId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Предприятие");
        table.AddColumn("Сотрудники");

        foreach (var enterprise in enterprises)
        {
            var employees = enterprise.EmployeeClientIds
                .Select(GetClientDisplayName)
                .ToList();

            var employeesText = employees.Count == 0
                ? "-"
                : string.Join(", ", employees);

            table.AddRow(
                enterprise.Id.ToString(),
                Markup.Escape(enterprise.Name),
                Markup.Escape(employeesText));
        }

        AnsiConsole.Write(table);
    }

    private void ShowPendingSalaryApplications(int managerId)
    {
        var applications = _managerService.GetPendingSalaryApplications(managerId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Клиент");
        table.AddColumn("Предприятие");
        table.AddColumn("Сумма");

        foreach (var application in applications)
        {
            table.AddRow(
                application.Id.ToString(),
                Markup.Escape(GetClientDisplayName(application.ClientId)),
                Markup.Escape(GetEnterpriseName(application.EnterpriseId)),
                application.SalaryAmount.ToString("F2"));
        }

        AnsiConsole.Write(table);
    }

    private void ShowAllAccounts(int managerId)
    {
        var accounts = _managerService.GetAllAccounts(managerId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Клиент");
        table.AddColumn("Банк");
        table.AddColumn("Баланс");
        table.AddColumn("Статус");

        foreach (var account in accounts)
        {
            table.AddRow(
                account.Id.ToString(),
                Markup.Escape(GetClientDisplayName(account.ClientId)),
                Markup.Escape(GetBankName(account.BankId)),
                account.Balance.ToString("F2"),
                account.IsBlocked ? "[red]Blocked[/]" : "[green]Active[/]");
        }

        AnsiConsole.Write(table);
    }

    private void ShowAllDeposits(int managerId)
    {
        var deposits = _managerService.GetAllDeposits(managerId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Клиент");
        table.AddColumn("Банк");
        table.AddColumn("Баланс");
        table.AddColumn("Ставка %");
        table.AddColumn("Статус");

        foreach (var deposit in deposits)
        {
            table.AddRow(
                deposit.Id.ToString(),
                Markup.Escape(GetClientDisplayName(deposit.ClientId)),
                Markup.Escape(GetBankName(deposit.BankId)),
                deposit.Balance.ToString("F2"),
                deposit.InterestRate.ToString("F2"),
                deposit.IsBlocked ? "[red]Blocked[/]" : "[green]Active[/]");
        }

        AnsiConsole.Write(table);
    }

    private void ShowClientTransactionsForManager(int managerId, int clientId)
    {
        var transactions = _managerService.GetClientTransactions(managerId, clientId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("ID");
        table.AddColumn("Дата");
        table.AddColumn("Откуда");
        table.AddColumn("Куда");
        table.AddColumn("Сумма");
        table.AddColumn("Описание");

        foreach (var transaction in transactions)
        {
            table.AddRow(
                transaction.Id.ToString(),
                transaction.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                Markup.Escape(transaction.From),
                Markup.Escape(transaction.To),
                transaction.Amount.ToString("F2"),
                Markup.Escape(transaction.Description));
        }

        AnsiConsole.Write(table);
    }

    private void ShowAllLogs(int adminId)
    {
        var logs = _adminService.GetAllLogs(adminId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("logId");
        table.AddColumn("Дата");
        table.AddColumn("Роль");
        table.AddColumn("Пользователь");
        table.AddColumn("Код");
        table.AddColumn("Описание");
        table.AddColumn("Undo");

        foreach (var log in logs)
        {
            table.AddRow(
                log.Id.ToString(),
                log.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                log.ActorRole?.ToString() ?? "System",
                Markup.Escape(log.ActorLogin),
                Markup.Escape(log.ActionCode),
                Markup.Escape(log.Description),
                log.CanUndo ? "[green]Yes[/]" : "[grey]No[/]");
        }

        AnsiConsole.Write(table);
    }

    private void ShowUndoableActions(int adminId)
    {
        var undoables = _adminService.GetUndoableActions(adminId);

        var table = new Table().Border(TableBorder.Rounded);
        table.AddColumn("logId");
        table.AddColumn("Дата");
        table.AddColumn("Роль");
        table.AddColumn("Описание");

        foreach (var item in undoables)
        {
            table.AddRow(
                item.LogId.ToString(),
                item.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"),
                item.ActorRole.ToString(),
                Markup.Escape(item.Description));
        }

        AnsiConsole.Write(table);
    }

    private void DrawHeader()
    {
        var header = new Panel("[bold green]Управление финансовой системой[/]\n[grey]ООП + SOLID + DI + Spectre.Console[/]")
            .Border(BoxBorder.Double)
            .Header("LR1", Justify.Center);

        AnsiConsole.Write(header);

        var info = new Table().Border(TableBorder.Rounded);
        info.AddColumn("Роль");
        info.AddColumn("Логин");
        info.AddColumn("Пароль");
        info.AddRow("Менеджер", "manager", "manager123");
        info.AddRow("Администратор", "admin", "admin123");
        info.AddRow("Клиент (demo)", "ivan", "1234");

        AnsiConsole.Write(info);
    }

    private static string PromptMenu(string title, params string[] options)
    {
        return AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"[yellow]{Markup.Escape(title)}[/]")
                .AddChoices(options));
    }

    private static string AskRequiredString(string field)
    {
        while (true)
        {
            var value = AnsiConsole.Ask<string>($"{field}:").Trim();
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            AnsiConsole.MarkupLine("[red]Поле не может быть пустым.[/]");
        }
    }

    private static string AskPassword()
    {
        while (true)
        {
            var value = AnsiConsole.Prompt(new TextPrompt<string>("Пароль:").Secret()).Trim();
            if (value.Length >= 4)
            {
                return value;
            }

            AnsiConsole.MarkupLine("[red]Пароль должен содержать минимум 4 символа.[/]");
        }
    }

    private static int AskInt(string field)
    {
        while (true)
        {
            var raw = AnsiConsole.Ask<string>($"{field}:").Trim();
            if (int.TryParse(raw, out var value))
            {
                return value;
            }

            AnsiConsole.MarkupLine("[red]Введите корректное целое число.[/]");
        }
    }

    private static decimal AskDecimal(string field)
    {
        while (true)
        {
            var raw = AnsiConsole.Ask<string>($"{field}:").Trim().Replace(',', '.');
            if (decimal.TryParse(raw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }

            AnsiConsole.MarkupLine("[red]Введите корректное число.[/]");
        }
    }

    private static decimal AskPositiveDecimal(string field)
    {
        while (true)
        {
            var value = AskDecimal(field);
            if (value > 0)
            {
                return value;
            }

            AnsiConsole.MarkupLine("[red]Значение должно быть больше 0.[/]");
        }
    }

    private static ProductType AskProductType(string title)
    {
        var selected = PromptMenu(title, "Счет", "Вклад");
        return selected == "Счет" ? ProductType.Account : ProductType.Deposit;
    }

    private static bool AskBooleanChoice(string title, string trueLabel, string falseLabel)
    {
        var selected = PromptMenu(title, trueLabel, falseLabel);
        return selected == trueLabel;
    }

    private string GetBankName(int bankId)
    {
        return _dataStore.Banks.FirstOrDefault(item => item.Id == bankId)?.Name
            ?? $"Банк #{bankId}";
    }

    private string GetEnterpriseName(int enterpriseId)
    {
        return _dataStore.Enterprises.FirstOrDefault(item => item.Id == enterpriseId)?.Name
            ?? $"Предприятие #{enterpriseId}";
    }

    private string GetClientDisplayName(int clientId)
    {
        var client = _dataStore.Users.FirstOrDefault(item => item.Id == clientId && item.Role == UserRole.Client);
        return client is null
            ? $"Клиент #{clientId}"
            : $"{client.FullName} ({client.Login})";
    }

    private static void Pause()
    {
        AnsiConsole.MarkupLine("[grey]Нажмите Enter для продолжения...[/]");
        Console.ReadLine();
    }
}
