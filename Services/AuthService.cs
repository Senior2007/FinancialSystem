using LR1.Interfaces;
using LR1.Models;

namespace LR1.Services;

public class AuthService : IAuthService
{
    private readonly IDataStore _dataStore;
    private readonly ILoggerService _loggerService;
    private readonly IUndoService _undoService;

    public AuthService(IDataStore dataStore, ILoggerService loggerService, IUndoService undoService)
    {
        _dataStore = dataStore;
        _loggerService = loggerService;
        _undoService = undoService;
    }

    public User RegisterClient(string fullName, string login, string password)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new BusinessException("Имя клиента не может быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(login))
        {
            throw new BusinessException("Логин не может быть пустым.");
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
        {
            throw new BusinessException("Пароль должен содержать минимум 4 символа.");
        }

        if (_dataStore.Users.Any(item => string.Equals(item.Login, login, StringComparison.OrdinalIgnoreCase)))
        {
            throw new BusinessException("Пользователь с таким логином уже существует.");
        }

        var snapshotBefore = _dataStore.CreateSnapshot();

        var client = new User
        {
            Id = _dataStore.GenerateUserId(),
            FullName = fullName.Trim(),
            Login = login.Trim(),
            Password = password,
            Role = UserRole.Client,
            RegistrationStatus = RegistrationStatus.Pending
        };

        _dataStore.Users.Add(client);

        var log = _loggerService.Log(
            client,
            "CLIENT_REGISTER",
            $"Клиент '{client.Login}' зарегистрировался и ожидает подтверждения менеджера.",
            canUndo: true);

        _undoService.RegisterUndo(log, snapshotBefore);
        return client;
    }

    public User Authenticate(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            throw new BusinessException("Логин и пароль обязательны для входа.");
        }

        var user = _dataStore.Users.FirstOrDefault(item =>
            string.Equals(item.Login, login, StringComparison.OrdinalIgnoreCase) && item.Password == password);

        if (user is null)
        {
            throw new BusinessException("Неверный логин или пароль.");
        }

        if (user.Role == UserRole.Client && user.RegistrationStatus != RegistrationStatus.Approved)
        {
            throw new BusinessException("Регистрация клиента еще не подтверждена менеджером.");
        }

        _loggerService.Log(user, "AUTH_LOGIN", $"Пользователь '{user.Login}' вошел в систему.");
        return user;
    }
}
