using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public class StatusCodeLogFilter : ILogFilter
{
    public bool IsMatch(LogEntry entry, LogFilter filter)
    {
        if (filter.StatusCode.HasValue && entry.StatusCode != filter.StatusCode.Value)
            return false;

        if (!string.IsNullOrWhiteSpace(filter.Level) &&
            !entry.Level.Equals(filter.Level, StringComparison.OrdinalIgnoreCase))
            return false;

        return true;
    }
}
