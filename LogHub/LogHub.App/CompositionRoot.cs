using LogHub.Core.Configuration;
using LogHub.Core.Interfaces;
using LogHub.Core.Models;
using LogHub.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LogHub.App;

public static class CompositionRoot
{
    public static ServiceProvider Build(
        string logPath,
        string configPath)
    {
        var services = new ServiceCollection();

        ILogConfiguration configuration =
            new FileLogConfiguration(configPath);

        var settings = configuration.Load();

        var parserName = settings.GetValueOrDefault(
            "parser", "plain");

        var formatName = settings.GetValueOrDefault(
            "format", "plain");

        services.AddSingleton<ILogConfiguration>(
            configuration);

        services.AddSingleton<IConfigService>(_ =>
        {
            var config = new ConfigService();

            foreach (var pair in settings)
                config.SetValue(pair.Key, pair.Value);

            return config;
        });

        services.AddSingleton<ILogSource>(_ =>
            new FileLogSource(logPath));

        services.AddTransient<ILogParser>(_ =>
            parserName switch
            {
                "plain" => new PlainLogParser(),
                "nginx" => new NginxErrorLogParser(),
                _ => throw new NotSupportedException(parserName)
            });

        services.AddTransient<ILogFormatter>(_ =>
            formatName switch
            {
                "plain" => new PlainLogFormatter(),
                "json" => new JsonLogFormatter(),
                "csv" => new CsvLogFormatter(),
                "nginx" => new NginxLogFormatter(),
                _ => throw new NotSupportedException(formatName)
            });

        services.AddTransient<ILogFilter>(_ =>
            parserName == "nginx"
                ? new StatusCodeLogFilter()
                : new SeverityLogFilter());

        services.AddSingleton<LogSinkRegistry>(_ =>
            SinkDiscovery.Discover(
                typeof(LogSinkRegistry).Assembly));

        var sinkNames = settings.GetValueOrDefault(
            "sink", "console")
            .Split(',', StringSplitOptions.RemoveEmptyEntries |
                        StringSplitOptions.TrimEntries);

        if (sinkNames.Length == 0)
            throw new InvalidOperationException(
                "Не выбран ни один приёмник");

        foreach (var name in sinkNames)
        {
            services.AddScoped<ILogSink>(provider =>
                provider.GetRequiredService<LogSinkRegistry>()
                    .Create(
                        name,
                        settings,
                        provider.GetRequiredService<ILogFormatter>()));
        }

        int? statusCode = int.TryParse(
            settings.GetValueOrDefault("statusCode"),
            out var code) ? code : null;

        services.AddSingleton(new LogFilter(
            StatusCode: statusCode,
            MinSeverity: settings.GetValueOrDefault(
                "minSeverity", "Info")));

        services.AddScoped<LogPipeline>();

        return services.BuildServiceProvider(
            new ServiceProviderOptions
            {
                ValidateScopes = true,
                ValidateOnBuild = true
            });
    }
}
