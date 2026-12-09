using LogHub.Core.Models;
using LogHub.Core.Services;
using LogHub.Core.Interfaces;
using Xunit;

namespace LogHub.Tests;

public class AdditionalTests
{
    [Fact]
    public void PlainParser_RejectsInvalidLine()
    {
        var parser = new PlainLogParser();

        Assert.Null(parser.Parse("incorrect line"));
    }

    [Fact]
    public void PlainParser_RejectsInvalidDate()
    {
        var parser = new PlainLogParser();

        Assert.Null(parser.Parse("invalid-date|Info|Message"));
    }

    [Fact]
    public void NginxParser_RejectsInvalidDate()
    {
        var parser = new NginxErrorLogParser();

        Assert.Null(parser.Parse(
            "2026/99/30 14:20:05 [error] 1234#0: Timeout, status: 504"));
    }

    [Fact]
    public void NginxParser_DoesNotInventStatusCode()
    {
        var parser = new NginxErrorLogParser();

        var entry = parser.Parse(
            "2026/11/30 14:20:05 [error] 1234#0: Timeout");

        Assert.NotNull(entry);
        Assert.Equal(0, entry.StatusCode);
    }

    [Fact]
    public void SeverityFilter_RejectsDebug()
    {
        var filter = new SeverityLogFilter();

        var entry = new LogEntry(
            new DateTime(2026, 1, 15),
            "Debug",
            0,
            "Debug message");

        Assert.False(filter.IsMatch(
            entry,
            new LogFilter(MinSeverity: "Info")));
    }

    [Fact]
    public void SeverityFilter_AcceptsCritical()
    {
        var filter = new SeverityLogFilter();

        var entry = new LogEntry(
            new DateTime(2026, 1, 15),
            "Critical",
            0,
            "Critical message");

        Assert.True(filter.IsMatch(
            entry,
            new LogFilter(MinSeverity: "Info")));
    }

    [Fact]
    public void Pipeline_SupportsMultipleSinks()
    {
        var source = new InMemoryLogSource(new[]
        {
            "2026-01-15T10:00:00|Info|Message"
        });

        var firstSink = new InMemoryLogSink();
        var secondSink = new InMemoryLogSink();

        var pipeline = new LogPipeline(
            source,
            new PlainLogParser(),
            new SeverityLogFilter(),
            new ILogSink[] { firstSink, secondSink });

        var result = pipeline.Process(
            new LogFilter(MinSeverity: "Info"));

        Assert.Equal(1, result.Written);
        Assert.Equal(0, result.Skipped);

        Assert.Single(firstSink.Entries);
        Assert.Single(secondSink.Entries);
        Assert.Equal(firstSink.Entries[0], secondSink.Entries[0]);
    }

    [Fact]
    public void Pipeline_ResetsCountersBetweenRuns()
    {
        var source = new InMemoryLogSource(new[]
        {
            "2026-01-15T10:00:00|Info|Message",
            "invalid line"
        });

        var pipeline = new LogPipeline(
            source,
            new PlainLogParser(),
            new SeverityLogFilter(),
            new[] { new InMemoryLogSink() });

        var criteria = new LogFilter(MinSeverity: "Info");

        var first = pipeline.Process(criteria);
        var second = pipeline.Process(criteria);

        Assert.Equal(1, first.Written);
        Assert.Equal(1, first.Skipped);
        Assert.Equal(first.Written, second.Written);
        Assert.Equal(first.Skipped, second.Skipped);
    }
}
