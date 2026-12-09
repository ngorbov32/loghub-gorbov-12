using LogHub.App;
using LogHub.Core.Models;
using LogHub.Core.Services;
using Microsoft.Extensions.DependencyInjection;

var logPath = args.Length > 0
    ? args[0]
    : "nginx_error.log";

var configPath = args.Length > 1
    ? args[1]
    : "loghub.config";

using var provider = CompositionRoot.Build(
    logPath, configPath);

using var scope = provider.CreateScope();

var pipeline = scope.ServiceProvider
    .GetRequiredService<LogPipeline>();

var criteria = scope.ServiceProvider
    .GetRequiredService<LogFilter>();

var result = pipeline.Process(criteria);

Console.WriteLine(
    $"Записано: {result.Written}, пропущено: {result.Skipped}");
