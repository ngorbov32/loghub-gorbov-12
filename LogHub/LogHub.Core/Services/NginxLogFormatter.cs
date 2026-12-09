using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public sealed class NginxLogFormatter : ILogFormatter
{
    public string Format(LogEntry entry)
    {
        return $"{entry.Timestamp:yyyy-MM-dd HH:mm:ss} | {entry.Level.ToUpperInvariant()} | HTTP {entry.StatusCode} | {entry.Message}";
    }
}
