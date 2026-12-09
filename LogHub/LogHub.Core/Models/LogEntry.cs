namespace LogHub.Core.Models;

public record LogEntry(
    DateTime Timestamp,
    string Level,
    int StatusCode,
    string Message
);
