using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public class FileLogSink(string outputPath) : ILogSink
{
    public void Write(IEnumerable<LogEntry> entries)
    {
        var lines = entries.Select(e =>
            $"{e.Timestamp:yyyy-MM-dd HH:mm:ss} | {e.Level.ToUpper()} | HTTP {e.StatusCode} | {e.Message}");
        File.WriteAllLines(outputPath, lines);
    }
}
