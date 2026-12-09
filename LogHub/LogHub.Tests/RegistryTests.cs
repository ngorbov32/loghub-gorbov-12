using LogHub.Core.Services;
using Xunit;

namespace LogHub.Tests;

public class RegistryTests
{
    [Fact]
    public void Registry_DiscoversNewSinkAutomatically()
    {
        var registry = SinkDiscovery.Discover(
            typeof(LogSinkRegistry).Assembly);

        var sink = registry.Create(
            "statistics",
            new Dictionary<string, string>(),
            new PlainLogFormatter());

        Assert.IsType<StatisticsLogSink>(sink);
    }

    [Fact]
    public void Registry_RejectsUnknownSink()
    {
        var registry = SinkDiscovery.Discover(
            typeof(LogSinkRegistry).Assembly);

        Assert.Throws<NotSupportedException>(() =>
            registry.Create(
                "unknown",
                new Dictionary<string, string>(),
                new PlainLogFormatter()));
    }
}
