using System.Collections.Concurrent;
using LogHub.Core.Interfaces;

namespace LogHub.Core.Configuration;

public sealed class ClassicConfigService : IConfigService
{
    private static ClassicConfigService? _instance;
    private static readonly object SyncRoot = new();

    private readonly ConcurrentDictionary<string, string> _values = new();

    private ClassicConfigService()
    {
    }

    public static ClassicConfigService Instance()
    {
        lock (SyncRoot)
        {
            return _instance ??= new ClassicConfigService();
        }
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
