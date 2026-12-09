namespace LogHub.Core.Models;

public record LogFilter(
    int? StatusCode = null,
    string? Level = null,
    string? MinSeverity = null
);
