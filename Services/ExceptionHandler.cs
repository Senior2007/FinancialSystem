using LR1.Interfaces;
using Spectre.Console;

namespace LR1.Services;

// Централизованная защита пользовательских сценариев от падений приложения.
public class ExceptionHandler : IExceptionHandler
{
    public void Run(Action action)
    {
        try
        {
            action();
        }
        catch (BusinessException ex)
        {
            AnsiConsole.MarkupLine($"[red]Ошибка:[/] {Markup.Escape(ex.Message)}");
        }
        catch (Exception ex)
        {
            AnsiConsole.MarkupLine($"[red]Непредвиденная ошибка:[/] {Markup.Escape(ex.Message)}");
        }
    }
}
