namespace LogHub.Core.Interfaces;

public interface ILogSinkFactory
{
    string Name { get; }

    ILogSink Create(
        IReadOnlyDictionary<string, string> settings,
        ILogFormatter formatter);
}
