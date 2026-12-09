using System.Collections.Concurrent;
using LogHub.Core.Interfaces;

namespace LogHub.Core.Configuration;

public sealed class ConfigService : IConfigService
{
    private readonly ConcurrentDictionary<string, string> _values = new();

    public ConfigService()
    {
    }

    public string? GetValue(string key)
    {
        return _values.TryGetValue(key, out var value)
            ? value
            : null;
    }

    public void SetValue(string key, string value)
    {
        _values[key] = value;
    }
}
