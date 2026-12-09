using System.Globalization;
using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public sealed class PlainLogParser : ILogParser
{
    public LogEntry? Parse(string rawLine)
    {
        var fields = rawLine.Split('|', 3);

        if (fields.Length != 3)
            return null;

        if (!DateTime.TryParse(
            fields[0],
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var timestamp))
        {
            return null;
        }

        return new LogEntry(
            timestamp,
            fields[1].Trim(),
            0,
            fields[2].Trim());
    }
}
