using Dapper;
using Microsoft.Data.Sqlite;

namespace ClinicHub.PartnerApi;

public sealed record CreateBooking(int PatientId, int SlotId);

public sealed class BookingRow
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int SlotId { get; set; }
}

public sealed class BookingStore(string connectionString)
{
    public SqliteConnection Open() => new(connectionString);

    public void CreateTables()
    {
        using var conn = Open();
        conn.Execute("""
            CREATE TABLE IF NOT EXISTS Bookings (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                PatientId INTEGER NOT NULL,
                SlotId    INTEGER NOT NULL,
                CreatedAt TEXT    NOT NULL DEFAULT (datetime('now')))
            """);
        // Add the tables your idempotency design needs here.
    }

    public async Task<long> InsertAsync(CreateBooking b)
    {
        using var conn = Open();
        return await conn.ExecuteScalarAsync<long>(
            "INSERT INTO Bookings (PatientId, SlotId) VALUES (@PatientId, @SlotId); SELECT last_insert_rowid();", b);
    }

    public async Task<IEnumerable<BookingRow>> ForPatientAsync(int patientId)
    {
        using var conn = Open();
        return await conn.QueryAsync<BookingRow>("SELECT Id, PatientId, SlotId FROM Bookings WHERE PatientId = @patientId", new { patientId });
    }
}
