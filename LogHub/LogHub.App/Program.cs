using LogHub.Core.Interfaces;
using LogHub.Core.Models;
using LogHub.Core.Services;

var logPath = args.Length > 0
    ? args[0]
    : "nginx_error.log";

var configPath = args.Length > 1
    ? args[1]
    : "loghub.config";

ILogConfiguration configuration =
    new FileLogConfiguration(configPath);

var settings = configuration.Load();

var parserName = settings.GetValueOrDefault(
    "parser", "plain");

ILogParser parser = parserName switch
{
    "nginx" => new NginxErrorLogParser(),
    "plain" => new PlainLogParser(),
    _ => throw new NotSupportedException(parserName)
};

var formatName = settings.GetValueOrDefault(
    "format", "plain");

ILogFormatter formatter = formatName switch
{
    "json" => new JsonLogFormatter(),
    "csv" => new CsvLogFormatter(),
    "nginx" => new NginxLogFormatter(),
    "plain" => new PlainLogFormatter(),
    _ => throw new NotSupportedException(formatName)
};

ILogFilter filter = parserName == "nginx"
    ? new StatusCodeLogFilter()
    : new SeverityLogFilter();

int? statusCode = int.TryParse(
    settings.GetValueOrDefault("statusCode"),
    out var code) ? code : null;

var criteria = new LogFilter(
    StatusCode: statusCode,
    MinSeverity: settings.GetValueOrDefault(
        "minSeverity", "Info"));

var registry = SinkDiscovery.Discover(
    typeof(LogSinkRegistry).Assembly);

var sinks = settings.GetValueOrDefault(
    "sink", "console")
    .Split(',', StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries)
    .Select(name => registry.Create(
        name, settings, formatter))
    .ToList();

if (sinks.Count == 0)
    throw new InvalidOperationException(
        "Не выбран ни один приёмник");

var pipeline = new LogPipeline(
    new FileLogSource(logPath),
    parser,
    filter,
    sinks);

var result = pipeline.Process(criteria);

Console.WriteLine(
    $"Записано: {result.Written}, пропущено: {result.Skipped}");
