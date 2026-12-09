using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public sealed class StatisticsLogSink : ILogSink
{
    public void Write(IEnumerable<LogEntry> entries)
    {
        Console.WriteLine(
            $"Statistics: received {entries.Count()} records");
    }
}
