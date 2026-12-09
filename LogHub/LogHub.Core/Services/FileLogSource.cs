using LogHub.Core.Interfaces;

namespace LogHub.Core.Services;

public class FileLogSource(string filePath) : ILogSource
{
    public IEnumerable<string> ReadLines() =>
        File.Exists(filePath) ? File.ReadLines(filePath) : [];
}
