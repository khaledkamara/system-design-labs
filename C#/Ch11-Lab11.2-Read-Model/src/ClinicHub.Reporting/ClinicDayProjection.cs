using Microsoft.Data.Sqlite;

namespace ClinicHub.Reporting;

/// <summary>One row of the managers' dashboard: one clinic, one day.</summary>
public sealed record ClinicDay(int ClinicId, DateOnly Day, int Booked, int Cancelled, int CheckedIn, decimal Revenue);

/// <summary>
/// Lab 11.2. Builds the dashboard's read model from the events, in Reporting's own SQLite database.
/// Step 1: design the table (create it in <see cref="CreateTables"/>). Step 2: the AppointmentCancelled handler,
/// safe to receive twice. The other events are here so the dashboard is complete.
/// Days are the clinic's calendar day; the lab's clinics are all in Egypt (Africa/Cairo).
/// </summary>
public sealed class ClinicDayProjection(string path)
{
    public string ConnectionString { get; } = $"Data Source={path};Pooling=False";

    public SqliteConnection Open()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        return conn;
    }

    public void CreateTables() => throw new NotImplementedException("Lab 11.2 step 1: design the read model's table");

    public Task HandleAsync(IntegrationEvent e) => throw new NotImplementedException("Lab 11.2 step 2: write the handlers");

    /// <summary>The dashboard's row for one clinic and day (zeros when nothing happened).</summary>
    public Task<ClinicDay> GetAsync(int clinicId, DateOnly day) => throw new NotImplementedException("Lab 11.2");
}
