using LogHub.Core.Configuration;
using LogHub.Core.Interfaces;
using LogHub.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace LogHub.Tests;

public class LifetimeTests
{
    [Fact]
    public void Singleton_ReturnsSameInstance()
    {
        var services = new ServiceCollection();

        services.AddSingleton<IConfigService, ConfigService>();

        using var provider = services.BuildServiceProvider();
        using var scope1 = provider.CreateScope();
        using var scope2 = provider.CreateScope();

        var first = scope1.ServiceProvider
            .GetRequiredService<IConfigService>();

        var second = scope2.ServiceProvider
            .GetRequiredService<IConfigService>();

        Assert.Same(first, second);
    }

    [Fact]
    public void Transient_ReturnsDifferentInstances()
    {
        var services = new ServiceCollection();

        services.AddTransient<ILogParser, PlainLogParser>();

        using var provider = services.BuildServiceProvider();

        var first = provider.GetRequiredService<ILogParser>();
        var second = provider.GetRequiredService<ILogParser>();

        Assert.NotSame(first, second);
    }

    [Fact]
    public void Scoped_ReturnsSameInstanceWithinScope()
    {
        var services = new ServiceCollection();

        services.AddScoped<ILogParser, PlainLogParser>();

        using var provider = services.BuildServiceProvider(
            validateScopes: true);

        using var scope1 = provider.CreateScope();
        using var scope2 = provider.CreateScope();

        var first = scope1.ServiceProvider
            .GetRequiredService<ILogParser>();

        var second = scope1.ServiceProvider
            .GetRequiredService<ILogParser>();

        var third = scope2.ServiceProvider
            .GetRequiredService<ILogParser>();

        Assert.Same(first, second);
        Assert.NotSame(first, third);
    }
}
