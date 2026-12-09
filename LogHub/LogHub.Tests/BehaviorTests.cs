using LogHub.Core.Models;
using LogHub.Core.Services;
using Xunit;

namespace LogHub.Tests;

public class BehaviorTests
{
    [Fact]
    public void Pipeline_PreservesOriginalBehavior()
    {
        var source = new InMemoryLogSource(new[]
        {
            "2026-01-15T10:00:00|Debug|Запуск приложения",
            "2026-01-15T10:00:01|Info|Конфигурация загружена",
            "строка без разделителей — будет пропущена",
            "2026-01-15T10:00:02|Error|Не удалось открыть файл",
            "2026-01-15T10:00:03|Critical|Нет связи с базой данных"
        });

        var sink = new InMemoryLogSink();

        var pipeline = new LogPipeline(
            source,
            new PlainLogParser(),
            new SeverityLogFilter(),
            new[] { sink });

        var result = pipeline.Process(
            new LogFilter(MinSeverity: "Info"));

        Assert.Equal(3, result.Written);
        Assert.Equal(2, result.Skipped);

        Assert.Equal(
            new[] { "Info", "Error", "Critical" },
            sink.Entries.Select(e => e.Level));

        var formatter = new PlainLogFormatter();

        Assert.Equal(
            new[]
            {
                "2026-01-15 10:00:01 [Info] Конфигурация загружена",
                "2026-01-15 10:00:02 [Error] Не удалось открыть файл",
                "2026-01-15 10:00:03 [Critical] Нет связи с базой данных"
            },
            sink.Entries.Select(formatter.Format));
    }
}
