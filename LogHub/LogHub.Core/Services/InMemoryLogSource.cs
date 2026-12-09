using LogHub.Core.Interfaces;

namespace LogHub.Core.Services;

public sealed class InMemoryLogSource(
    IEnumerable<string> lines) : ILogSource
{
    public IEnumerable<string> ReadLines()
    {
        return lines;
    }
}
