using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public class LogPipeline(
    ILogSource source,
    ILogParser parser,
    ILogFilter filter,
    IEnumerable<ILogSink> sinks)
{
    public IReadOnlyList<LogEntry> Execute(LogFilter criteria)
    {
        var matched = source.ReadLines()
            .Select(parser.Parse)
            .Where(entry => entry is not null && filter.IsMatch(entry, criteria))
            .Cast<LogEntry>()
            .ToList();

        foreach (var sink in sinks)
            sink.Write(matched);

        return matched;
    }
}
