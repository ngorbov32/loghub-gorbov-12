using LogHub.Core.Interfaces;
using LogHub.Core.Models;
using Microsoft.Data.Sqlite;

namespace LogHub.Core.Services;

public class SqliteLogSink(string dbPath) : ILogSink
{
    public void Write(IEnumerable<LogEntry> entries)
    {
        using var connection = new SqliteConnection($"Data Source={dbPath}");
        connection.Open();

        using var createCmd = connection.CreateCommand();
        createCmd.CommandText = """
            CREATE TABLE IF NOT EXISTS ErrorLogs (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Timestamp TEXT NOT NULL,
                Level TEXT NOT NULL,
                StatusCode INTEGER NOT NULL,
                Message TEXT NOT NULL
            );
            """;
        createCmd.ExecuteNonQuery();

        foreach (var entry in entries)
        {
            using var insertCmd = connection.CreateCommand();
            insertCmd.CommandText = """
                INSERT INTO ErrorLogs (Timestamp, Level, StatusCode, Message)
                VALUES ($ts, $lvl, $code, $msg);
                """;
            insertCmd.Parameters.AddWithValue("$ts", entry.Timestamp.ToString("O"));
            insertCmd.Parameters.AddWithValue("$lvl", entry.Level);
            insertCmd.Parameters.AddWithValue("$code", entry.StatusCode);
            insertCmd.Parameters.AddWithValue("$msg", entry.Message);
            insertCmd.ExecuteNonQuery();
        }
    }
}
