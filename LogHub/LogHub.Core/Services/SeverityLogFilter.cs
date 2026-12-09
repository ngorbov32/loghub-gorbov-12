using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public sealed class SeverityLogFilter : ILogFilter
{
    private static readonly Dictionary<string, int> Levels = new()
    {
        ["Debug"] = 0,
        ["Info"] = 1,
        ["Warning"] = 2,
        ["Error"] = 3,
        ["Critical"] = 4
    };

    private static int GetSeverity(string level)
    {
        return Levels.TryGetValue(level, out int value)
            ? value
            : 1;
    }

    public bool IsMatch(LogEntry entry, LogFilter filter)
    {
        return GetSeverity(entry.Level) >=
            GetSeverity(filter.MinSeverity ?? "Info");
    }
}
