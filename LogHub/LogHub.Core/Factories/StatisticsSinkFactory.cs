using LogHub.Core.Interfaces;
using LogHub.Core.Services;

namespace LogHub.Core.Factories;

public sealed class StatisticsSinkFactory : ILogSinkFactory
{
    public string Name => "statistics";

    public ILogSink Create(
        IReadOnlyDictionary<string, string> settings,
        ILogFormatter formatter)
    {
        return new StatisticsLogSink();
    }
}
