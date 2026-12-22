using Dapper;
using Microsoft.Data.Sqlite;

namespace ClinicHub.CapacityRace;

/// <summary>A test database with one table: each session has a capacity and a count of places taken.</summary>
public sealed class SessionStore(string path)
{
    public string ConnectionString { get; } = $"Data Source={path};Pooling=False;Default Timeout=30";

    public SqliteConnection Open()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        conn.Execute("PRAGMA busy_timeout = 30000;");
        return conn;
    }

    public void Reset(int sessionId, int capacity)
    {
        using var conn = Open();
        conn.Execute("PRAGMA journal_mode = WAL;");
        conn.Execute("CREATE TABLE IF NOT EXISTS Sessions (Id INTEGER PRIMARY KEY, Capacity INTEGER NOT NULL, Booked INTEGER NOT NULL)");
        conn.Execute("DELETE FROM Sessions WHERE Id = @sessionId", new { sessionId });
        conn.Execute("INSERT INTO Sessions (Id, Capacity, Booked) VALUES (@sessionId, @capacity, 0)", new { sessionId, capacity });
    }

    public int BookedIn(int sessionId)
    {
        using var conn = Open();
        return conn.ExecuteScalar<int>("SELECT Booked FROM Sessions WHERE Id = @sessionId", new { sessionId });
    }
}

public interface IBooker
{
    /// <summary>Takes one place in the session. Returns false when the session is full.</summary>
    Task<bool> TryTakePlaceAsync(int sessionId);
}

/// <summary>
/// The pattern that breaks: read the capacity, decide, then write. The pause stands in for everything that happens
/// between the two steps in real code (validation, an insurance check, a slow network).
/// </summary>
public sealed class CheckThenActBooker(SessionStore store, TimeSpan pause) : IBooker
{
    public async Task<bool> TryTakePlaceAsync(int sessionId)
    {
        using var conn = store.Open();
        var s = await conn.QuerySingleAsync<(long Capacity, long Booked)>(
            "SELECT Capacity, Booked FROM Sessions WHERE Id = @sessionId", new { sessionId });
        if (s.Booked >= s.Capacity) return false;

        await Task.Delay(pause);

        await conn.ExecuteAsync("UPDATE Sessions SET Booked = Booked + 1 WHERE Id = @sessionId", new { sessionId });
        return true;
    }
}

/// <summary>
/// Your guard: one statement that checks and writes at once, so the database decides who gets the last place.
/// The caller learns the answer from the number of rows the statement changed.
/// </summary>
public sealed class ConditionalUpdateBooker(SessionStore store) : IBooker
{
    public Task<bool> TryTakePlaceAsync(int sessionId) =>
        throw new NotImplementedException("Lab 6.2: write the single conditional UPDATE");
}
