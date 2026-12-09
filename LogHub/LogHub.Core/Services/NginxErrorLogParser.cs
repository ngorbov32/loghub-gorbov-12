using System.Globalization;
using System.Text.RegularExpressions;
using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public partial class NginxErrorLogParser : ILogParser
{
    [GeneratedRegex(@"^(?<date>\d{4}/\d{2}/\d{2} \d{2}:\d{2}:\d{2}) \[(?<level>\w+)\] \d+#\d+: (?<msg>.*?)(?:, status: (?<status>\d{3}))?$")]
    private static partial Regex LogRegex();

    public LogEntry? Parse(string rawLine)
    {
        if (string.IsNullOrWhiteSpace(rawLine))
            return null;

        var match = LogRegex().Match(rawLine);

        if (!match.Success)
            return null;

        if (!DateTime.TryParseExact(
            match.Groups["date"].Value,
            "yyyy/MM/dd HH:mm:ss",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var timestamp))
        {
            return null;
        }

        var level = match.Groups["level"].Value;

        var status = match.Groups["status"].Success
            ? int.Parse(match.Groups["status"].Value)
            : 0;

        var message = match.Groups["msg"].Value.Trim();

        return new LogEntry(
            timestamp,
            level,
            status,
            message);
    }
}
