using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public class LogPipeline(
    ILogSource source,
    ILogParser parser,
    ILogFilter filter,
    IEnumerable<ILogSink> sinks)
{
    public ProcessingResult Process(LogFilter criteria)
    {
        var matched = new List<LogEntry>();
        int skipped = 0;

        foreach (var line in source.ReadLines())
        {
            var entry = parser.Parse(line);

            if (entry is null ||
                !filter.IsMatch(entry, criteria))
            {
                skipped++;
                continue;
            }

            matched.Add(entry);
        }

        foreach (var sink in sinks)
        {
            sink.Write(matched);
        }

        return new ProcessingResult(
            matched.AsReadOnly(),
            matched.Count,
            skipped);
    }

    public IReadOnlyList<LogEntry> Execute(LogFilter criteria)
    {
        return Process(criteria).Entries;
    }
}
