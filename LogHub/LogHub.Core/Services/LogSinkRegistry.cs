using LogHub.Core.Interfaces;

namespace LogHub.Core.Services;

public sealed class LogSinkRegistry
{
    private readonly Dictionary<string, ILogSinkFactory> factories =
        new(StringComparer.OrdinalIgnoreCase);

    public void Register(ILogSinkFactory factory)
    {
        factories.Add(factory.Name, factory);
    }

    public ILogSink Create(
        string name,
        IReadOnlyDictionary<string, string> settings,
        ILogFormatter formatter)
    {
        if (!factories.TryGetValue(name, out var factory))
        {
            throw new NotSupportedException(
                $"Приёмник '{name}' не поддерживается");
        }

        return factory.Create(settings, formatter);
    }
}
