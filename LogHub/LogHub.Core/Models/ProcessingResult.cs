namespace LogHub.Core.Models;

public sealed record ProcessingResult(
    IReadOnlyList<LogEntry> Entries,
    int Written,
    int Skipped
);
