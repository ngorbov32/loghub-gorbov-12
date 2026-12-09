namespace LogHub.Core.Interfaces;

public interface ILogConfiguration
{
    IReadOnlyDictionary<string, string> Load();
}
