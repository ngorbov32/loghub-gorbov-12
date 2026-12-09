using LogHub.Core.Interfaces;
using LogHub.Core.Models;

namespace LogHub.Core.Services;

public sealed class ConsoleLogSink(
    ILogFormatter formatter) : ILogSink
{
    public void Write(IEnumerable<LogEntry> entries)
    {
        foreach (var entry in entries)
        {
            var previous = Console.ForegroundColor;

            try
            {
                Console.ForegroundColor =
                    entry.Level is "Error" or "Critical"
                        ? ConsoleColor.Red
                        : ConsoleColor.Gray;

                Console.WriteLine(formatter.Format(entry));
            }
            finally
            {
                Console.ForegroundColor = previous;
            }
        }
    }
}
