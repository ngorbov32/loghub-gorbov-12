using LogHub.Core.Models;
using LogHub.Core.Services;
using Xunit;

namespace LogHub.Tests;

public class LogHubTests
{
    [Fact]
    public void Parser_ExtractsStatusCodeAndLevel_FromNginxErrorLine()
    {
        var parser = new NginxErrorLogParser();
        var line = "2026/11/30 14:20:05 [error] 1234#0: *56 upstream timed out, status: 504";

        var entry = parser.Parse(line);

        Assert.NotNull(entry);
        Assert.Equal("error", entry.Level);
        Assert.Equal(504, entry.StatusCode);
    }

    [Fact]
    public void Filter_MatchesOnlyRequestedStatusCode()
    {
        var filter = new StatusCodeLogFilter();
        var entry504 = new LogEntry(DateTime.Now, "error", 504, "Timeout");
        var entry502 = new LogEntry(DateTime.Now, "error", 502, "Bad Gateway");

        Assert.True(filter.IsMatch(entry504, new LogFilter(StatusCode: 504)));
        Assert.False(filter.IsMatch(entry502, new LogFilter(StatusCode: 504)));
    }
}
