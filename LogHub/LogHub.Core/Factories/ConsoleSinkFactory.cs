using LogHub.Core.Interfaces;
using LogHub.Core.Services;

namespace LogHub.Core.Factories;

public sealed class ConsoleSinkFactory : ILogSinkFactory
{
    public string Name => "console";

    public ILogSink Create(
        IReadOnlyDictionary<string, string> settings,
        ILogFormatter formatter)
    {
        return new ConsoleLogSink(formatter);
    }
}
