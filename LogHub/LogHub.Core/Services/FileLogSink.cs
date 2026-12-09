using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public sealed class FileLogSink : ILogSink
{
    private readonly string outputPath;
    private readonly ILogFormatter formatter;

    public FileLogSink(
        string outputPath,
        ILogFormatter formatter)
    {
        this.outputPath = outputPath;
        this.formatter = formatter;
    }

    public FileLogSink(string outputPath)
        : this(outputPath, new NginxLogFormatter())
    {
    }

    public void Write(IEnumerable<LogEntry> entries)
    {
        File.WriteAllLines(
            outputPath,
            entries.Select(formatter.Format));
    }
}
