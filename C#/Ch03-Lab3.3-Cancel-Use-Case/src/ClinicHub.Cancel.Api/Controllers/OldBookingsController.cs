using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

namespace ClinicHub.Cancel.Api.Controllers;

/// <summary>
/// The cancel action from ClinicHub's old controller, as printed in the workbook (Lab 3.3), on SQLite instead of
/// SQL Server. Pin down what it does with characterisation tests before you change a line.
/// </summary>
[ApiController]
[Route("bookings")]
public class OldBookingsController(IConfiguration config) : ControllerBase
{
    private static readonly int NileCareId = 1;
    private readonly IConfiguration _config = config;
    private readonly string _smsUrl = config["SmsUrl"] ?? "http://localhost:5999/sms";

    [HttpPost("cancel/{id}")]
    public async Task<IActionResult> Cancel(int id)
    {
        using var conn = new SqliteConnection(_config["Db"]);
        var b = await conn.QuerySingleOrDefaultAsync<BookingRow>(
            "SELECT * FROM Bookings WHERE Id = @id", new { id });
        if (b == null) return NotFound();
        if (b.Status == "Cancelled") return BadRequest("Already cancelled");
        var noShowHours = b.ChainId == NileCareId ? 4 : 2;
        var status = DateTime.UtcNow > b.StartUtc.AddHours(-noShowHours)
            ? "NoShow" : "Cancelled";
        await conn.ExecuteAsync(
            "UPDATE Bookings SET Status = @status WHERE Id = @id", new { status, id });
        await new HttpClient().PostAsync(_smsUrl,
            new StringContent($"Your visit on {b.StartUtc:dd MMM HH:mm} is cancelled"));
        return Ok(new { status });
    }
}

public class BookingRow
{
    public int Id { get; set; }
    public int ChainId { get; set; }
    public int PatientId { get; set; }
    public DateTime StartUtc { get; set; }
    public string Status { get; set; } = "";
}
