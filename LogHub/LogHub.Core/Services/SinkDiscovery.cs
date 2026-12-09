using System.Reflection;
using LogHub.Core.Interfaces;

namespace LogHub.Core.Services;

public static class SinkDiscovery
{
    public static LogSinkRegistry Discover(Assembly assembly)
    {
        var registry = new LogSinkRegistry();

        var factoryTypes = assembly.GetTypes()
            .Where(type =>
                typeof(ILogSinkFactory).IsAssignableFrom(type) &&
                type.IsClass &&
                !type.IsAbstract &&
                type.GetConstructor(Type.EmptyTypes) != null);

        foreach (var type in factoryTypes)
        {
            if (Activator.CreateInstance(type)
                is ILogSinkFactory factory)
            {
                registry.Register(factory);
            }
        }

        return registry;
    }
}
