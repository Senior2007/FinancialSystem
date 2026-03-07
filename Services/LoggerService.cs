using LR1.Interfaces;
using LR1.Models;

namespace LR1.Services;

public class LoggerService : ILoggerService
{
    private readonly IDataStore _dataStore;

    public LoggerService(IDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public LogEntry Log(User? actor, string actionCode, string description, bool canUndo = false)
    {
        var log = new LogEntry
        {
            Id = _dataStore.GenerateLogId(),
            CreatedAt = DateTime.Now,
            ActionCode = actionCode,
            Description = description,
            ActorId = actor?.Id,
            ActorLogin = actor?.Login ?? "system",
            ActorRole = actor?.Role,
            CanUndo = canUndo
        };

        _dataStore.Logs.Add(log);
        return log;
    }
}
