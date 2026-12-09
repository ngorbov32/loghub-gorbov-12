using System.Text.Json;
using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public sealed class JsonLogFormatter : ILogFormatter
{
    public string Format(LogEntry entry)
    {
        return JsonSerializer.Serialize(new
        {
            date = entry.Timestamp.ToString("O"),
            level = entry.Level.ToLowerInvariant(),
            message = entry.Message
        });
    }
}
