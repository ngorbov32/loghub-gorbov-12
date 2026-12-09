using LogHub.Core.Interfaces;
using LogHub.Core.Services;

namespace LogHub.Core.Factories;

public sealed class SqliteSinkFactory : ILogSinkFactory
{
    public string Name => "sqlite";

    public ILogSink Create(
        IReadOnlyDictionary<string, string> settings,
        ILogFormatter formatter)
    {
        var path = settings.GetValueOrDefault(
            "database", "loghub.db");

        return new SqliteLogSink(path);
    }
}
