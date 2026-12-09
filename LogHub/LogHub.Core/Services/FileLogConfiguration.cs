using LogHub.Core.Interfaces;

namespace LogHub.Core.Services;

public sealed class FileLogConfiguration(
    string path) : ILogConfiguration
{
    public IReadOnlyDictionary<string, string> Load()
    {
        var settings = new Dictionary<string, string>
        {
            ["sink"] = "console",
            ["minSeverity"] = "Info",
            ["format"] = "plain",
            ["parser"] = "plain"
        };

        if (!File.Exists(path))
            return settings;

        foreach (var line in File.ReadLines(path))
        {
            if (string.IsNullOrWhiteSpace(line) ||
                line.TrimStart().StartsWith("#"))
            {
                continue;
            }

            var parts = line.Split('=', 2);

            if (parts.Length == 2)
            {
                settings[parts[0].Trim()] =
                    parts[1].Trim();
            }
        }

        return settings;
    }
}
