using LogHub.Core.Configuration;
using LogHub.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace LogHub.Tests;

public class SingletonTests
{
    [Fact]
    public void Classic_ReturnsSameInstance()
    {
        Assert.Same(
            ClassicConfigService.Instance(),
            ClassicConfigService.Instance());
    }

    [Fact]
    public void Classic_SharesGlobalState()
    {
        var first = ClassicConfigService.Instance();
        var second = ClassicConfigService.Instance();

        first.SetValue("classic-test", "file");

        Assert.Equal("file",
            second.GetValue("classic-test"));
    }

    [Fact]
    public void Lazy_ReturnsSameInstance()
    {
        Assert.Same(
            LazyConfigService.Instance(),
            LazyConfigService.Instance());
    }

    [Fact]
    public void Lazy_SharesGlobalState()
    {
        var first = LazyConfigService.Instance();
        var second = LazyConfigService.Instance();

        first.SetValue("lazy-test", "console");

        Assert.Equal("console",
            second.GetValue("lazy-test"));
    }

    [Fact]
    public void Container_ReturnsSameInstance()
    {
        using var provider = new ServiceCollection()
            .AddSingleton<IConfigService, ConfigService>()
            .BuildServiceProvider();

        Assert.Same(
            provider.GetRequiredService<IConfigService>(),
            provider.GetRequiredService<IConfigService>());
    }

    [Fact]
    public void Container_IsolatesState()
    {
        using var first = new ServiceCollection()
            .AddSingleton<IConfigService, ConfigService>()
            .BuildServiceProvider();

        using var second = new ServiceCollection()
            .AddSingleton<IConfigService, ConfigService>()
            .BuildServiceProvider();

        var a = first.GetRequiredService<IConfigService>();
        var b = second.GetRequiredService<IConfigService>();

        a.SetValue("profile", "file");

        Assert.NotSame(a, b);
        Assert.Null(b.GetValue("profile"));
    }

    [Fact]
    public void ConfigService_InstancesAreIndependent()
    {
        var first = new ConfigService();
        var second = new ConfigService();

        first.SetValue("profile", "console");

        Assert.Null(second.GetValue("profile"));
    }
}
