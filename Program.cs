using LR1.Interfaces;
using LR1.Services;
using LR1.UI;
using Microsoft.Extensions.DependencyInjection;
using Spectre.Console;

// Композиционный корень приложения: здесь связываются интерфейсы и реализации.
var services = new ServiceCollection();

services.AddSingleton<IDataStore, InMemoryDataStore>();
services.AddSingleton<ILoggerService, LoggerService>();
services.AddSingleton<IUndoService, UndoService>();

services.AddSingleton<IAuthService, AuthService>();
services.AddSingleton<IClientService, ClientService>();
services.AddSingleton<IManagerService, ManagerService>();
services.AddSingleton<IAdminService, AdminService>();

services.AddSingleton<IAppInitializer, AppInitializer>();
services.AddSingleton<IExceptionHandler, ExceptionHandler>();
services.AddSingleton<IConsoleUi, ConsoleUi>();

var provider = services.BuildServiceProvider();

try
{
    // Первичная загрузка демонстрационных данных выполняется один раз.
    provider.GetRequiredService<IAppInitializer>().Seed();
    provider.GetRequiredService<IConsoleUi>().Run();
}
catch (Exception ex)
{
    AnsiConsole.MarkupLine($"[red]Критическая ошибка:[/] {Markup.Escape(ex.Message)}");
}
