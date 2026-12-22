using ClinicHub.Api.Tracing;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace ClinicHub.Api.Bookings;

public record BookRequest(int SessionId, int PatientId);

/// <summary>
/// ClinicHub's booking code as Chapter 1 finds it: rules, SQL and the call to the SMS provider all live in the
/// controller, and the patient waits for every step. Later chapters take this apart; here it is the "before".
/// </summary>
[ApiController]
[Route("api/bookings")]
public class BookingsController(IConfiguration config, SmsProvider sms, HopTimer hops) : ControllerBase
{
    private const int NileCareId = 1;

    [HttpPost]
    public async Task<IActionResult> Book(BookRequest request)
    {
        using var conn = new SqliteConnection(config.GetConnectionString("ClinicHub"));

        var session = await hops.Time("db: read session", () => conn.QuerySingleOrDefaultAsync<SessionRow>(
            "SELECT Id, ChainId, StartUtc, Capacity FROM Sessions WHERE Id = @id", new { id = request.SessionId }));
        if (session == null) return NotFound();

        var patient = await hops.Time("db: read patient", () => conn.QuerySingleOrDefaultAsync<PatientRow>(
            "SELECT Id, Phone FROM Patients WHERE Id = @id", new { id = request.PatientId }));
        if (patient == null) return BadRequest("Unknown patient");

        var taken = await hops.Time("db: count bookings", () => conn.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Bookings WHERE SessionId = @id AND Status = 'Booked'", new { id = session.Id }));
        if (taken >= session.Capacity) return Conflict("Session is full");

        var id = await hops.Time("db: insert booking", () => conn.ExecuteScalarAsync<long>(
            """
            INSERT INTO Bookings (ChainId, SessionId, PatientId, StartUtc, Status)
            VALUES (@ChainId, @SessionId, @PatientId, @StartUtc, 'Booked');
            SELECT last_insert_rowid();
            """,
            new { session.ChainId, SessionId = session.Id, PatientId = patient.Id, session.StartUtc }));

        // The patient is still waiting while we talk to the SMS provider.
        await hops.Time("sms: send confirmation", () => sms.SendAsync(patient.Phone,
            $"Your visit on {session.StartUtc:dd MMM HH:mm} is booked"));

        return Ok(new { id, status = "Booked" });
    }

    [HttpPost("cancel/{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        using var conn = new SqliteConnection(config.GetConnectionString("ClinicHub"));
        var b = await hops.Time("db: read booking", () => conn.QuerySingleOrDefaultAsync<BookingRow>(
            "SELECT * FROM Bookings WHERE Id = @id", new { id }));
        if (b == null) return NotFound();
        if (b.Status == "Cancelled") return BadRequest("Already cancelled");

        var noShowHours = b.ChainId == NileCareId ? 4 : 2;
        var status = DateTime.UtcNow > b.StartUtc.AddHours(-noShowHours) ? "NoShow" : "Cancelled";
        await hops.Time("db: update booking", () => conn.ExecuteAsync(
            "UPDATE Bookings SET Status = @status WHERE Id = @id", new { status, id }));

        var phone = await conn.ExecuteScalarAsync<string>("SELECT Phone FROM Patients WHERE Id = @id", new { id = b.PatientId });
        await hops.Time("sms: send cancellation", () => sms.SendAsync(phone ?? "",
            $"Your visit on {b.StartUtc:dd MMM HH:mm} is cancelled"));
        return Ok(new { status });
    }

    [HttpGet]
    public async Task<IActionResult> List(int patientId)
    {
        using var conn = new SqliteConnection(config.GetConnectionString("ClinicHub"));
        var rows = await hops.Time("db: list bookings", () => conn.QueryAsync<BookingRow>(
            "SELECT * FROM Bookings WHERE PatientId = @patientId ORDER BY StartUtc", new { patientId }));
        return Ok(rows);
    }

    private sealed class SessionRow { public int Id { get; set; } public int ChainId { get; set; } public DateTime StartUtc { get; set; } public int Capacity { get; set; } }
    private sealed class PatientRow { public int Id { get; set; } public string Phone { get; set; } = ""; }
    public sealed class BookingRow
    {
        public int Id { get; set; }
        public int ChainId { get; set; }
        public int SessionId { get; set; }
        public int PatientId { get; set; }
        public DateTime StartUtc { get; set; }
        public string Status { get; set; } = "";
    }
}
