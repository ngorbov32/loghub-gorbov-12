using LogHub.Core.Models;

namespace LogHub.Core.Interfaces;

public interface ILogFormatter
{
    string Format(LogEntry entry);
}
