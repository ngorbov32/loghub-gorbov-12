using LogHub.Core.Interfaces;
using LogHub.Core.Models;
using LogHub.Core.Services;

var logPath = args.Length > 0 ? args[0] : "nginx_error.log";
var targetStatus = args.Length > 1 && int.TryParse(args[1], out var code) ? code : 504;

ILogSource source = new FileLogSource(logPath);
ILogParser parser = new NginxErrorLogParser();
ILogFilter filter = new StatusCodeLogFilter();
ILogSink[] sinks =
[
    new FileLogSink("filtered_errors.txt"),
    new SqliteLogSink("loghub.db")
];

var pipeline = new LogPipeline(source, parser, filter, sinks);
var results = pipeline.Execute(new LogFilter(StatusCode: targetStatus));

Console.WriteLine($"Найдено записей с кодом ответа {targetStatus}: {results.Count}");
foreach (var item in results)
{
    Console.WriteLine($"[{item.Timestamp:HH:mm:ss}] [{item.Level}] HTTP {item.StatusCode} -> {item.Message}");
}
