using Dapper;
using Microsoft.Data.Sqlite;

namespace ClinicHub.Payments;

/// <summary>The payment attempt states from the lab.</summary>
public enum AttemptState { Created, Submitted, Succeeded, Failed, Unknown, Refunded }

/// <summary>Payments' own SQLite database: payment attempts, and events raised for a person to review.</summary>
public sealed class PaymentsDb(string path)
{
    public string ConnectionString { get; } = $"Data Source={path};Pooling=False";

    public SqliteConnection Open()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public void Create()
    {
        using var conn = Open();
        conn.Execute("""
            CREATE TABLE IF NOT EXISTS PaymentAttempts (Id TEXT PRIMARY KEY, State TEXT NOT NULL);
            CREATE TABLE IF NOT EXISTS Reviews (Id INTEGER PRIMARY KEY AUTOINCREMENT, AttemptId TEXT, EventId TEXT, Reason TEXT);
            """);
        // Add the table your handler needs to remember which events it has handled.
    }

    public void AddAttempt(string id, AttemptState state)
    {
        using var conn = Open();
        conn.Execute("INSERT INTO PaymentAttempts (Id, State) VALUES (@id, @state)", new { id, state = state.ToString() });
    }

    public AttemptState StateOf(string attemptId)
    {
        using var conn = Open();
        return Enum.Parse<AttemptState>(conn.ExecuteScalar<string>("SELECT State FROM PaymentAttempts WHERE Id = @attemptId", new { attemptId })!);
    }

    public int ReviewsFor(string attemptId)
    {
        using var conn = Open();
        return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Reviews WHERE AttemptId = @attemptId", new { attemptId });
    }
}
