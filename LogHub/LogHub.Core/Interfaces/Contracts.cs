using LogHub.Core.Models;

namespace LogHub.Core.Interfaces;

public interface ILogSource
{
    IEnumerable<string> ReadLines();
}

public interface ILogParser
{
    LogEntry? Parse(string rawLine);
}

public interface ILogFilter
{
    bool IsMatch(LogEntry entry, LogFilter filter);
}

public interface ILogSink
{
    void Write(IEnumerable<LogEntry> entries);
}
