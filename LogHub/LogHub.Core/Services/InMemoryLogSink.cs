using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public sealed class InMemoryLogSink : ILogSink
{
    private readonly List<LogEntry> entries = new();

    public IReadOnlyList<LogEntry> Entries =>
        entries.AsReadOnly();

    public void Write(IEnumerable<LogEntry> records)
    {
        entries.AddRange(records);
    }
}
