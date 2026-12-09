using System.Collections.Concurrent;
using LogHub.Core.Interfaces;

namespace LogHub.Core.Configuration;

public sealed class LazyConfigService : IConfigService
{
    private static readonly Lazy<LazyConfigService> _instance =
        new(() => new LazyConfigService());

    private readonly ConcurrentDictionary<string, string> _values = new();

    private LazyConfigService()
    {
    }

    public static LazyConfigService Instance()
    {
        return _instance.Value;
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
