using LR1.Models;

namespace LR1.Interfaces;

public interface ILoggerService
{
    LogEntry Log(User? actor, string actionCode, string description, bool canUndo = false);
}
