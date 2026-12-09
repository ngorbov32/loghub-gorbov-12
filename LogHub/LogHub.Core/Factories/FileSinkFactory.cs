using LogHub.Core.Interfaces;
using LogHub.Core.Services;

namespace LogHub.Core.Factories;

public sealed class FileSinkFactory : ILogSinkFactory
{
    public string Name => "file";

    public ILogSink Create(
        IReadOnlyDictionary<string, string> settings,
        ILogFormatter formatter)
    {
        var path = settings.GetValueOrDefault(
            "output", $"logs-{DateTime.Now:yyyyMMdd}.txt");

        return new FileLogSink(path, formatter);
    }
}
