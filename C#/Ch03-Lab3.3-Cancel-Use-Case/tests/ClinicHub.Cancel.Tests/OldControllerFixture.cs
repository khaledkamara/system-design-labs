using Dapper;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicHub.Cancel.Tests;

/// <summary>
/// Runs the old controller for characterisation tests: a fresh SQLite file, and a fake SMS provider listening on a
/// real local port (the old code makes its own HttpClient, so nothing can be swapped in).
/// </summary>
public sealed class OldControllerFixture : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"cancel-{Guid.NewGuid():N}.db");
    private WebApplication? _sms;
    private string _smsUrl = "";

    public string ConnectionString => $"Data Source={_dbPath};Pooling=False";

    /// <summary>Every SMS text the old code sent, in order.</summary>
    public List<string> SmsTexts { get; } = [];

    public async ValueTask InitializeAsync()
    {
        var builder = WebApplication.CreateSlimBuilder();
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        _sms = builder.Build();
        _sms.MapPost("/sms", async (HttpRequest request) =>
        {
            using var reader = new StreamReader(request.Body);
            var text = await reader.ReadToEndAsync();
            lock (SmsTexts) SmsTexts.Add(text);
            return Results.Ok();
        });
        await _sms.StartAsync();
        var address = _sms.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();
        _smsUrl = $"{address}/sms";
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("Db", ConnectionString);
        builder.UseSetting("SmsUrl", _smsUrl);
        builder.UseEnvironment("Testing");
    }

    /// <summary>Puts a booking straight into the table and returns its id.</summary>
    public int SeedBooking(int chainId, DateTime startUtc, string status = "Booked", int patientId = 1)
    {
        _ = Server;   // make sure the app has started and created the table
        using var conn = new SqliteConnection(ConnectionString);
        return conn.ExecuteScalar<int>(
            """
            INSERT INTO Bookings (ChainId, PatientId, StartUtc, Status) VALUES (@chainId, @patientId, @startUtc, @status);
            SELECT last_insert_rowid();
            """,
            new { chainId, patientId, startUtc, status });
    }

    public string StatusOf(int bookingId)
    {
        using var conn = new SqliteConnection(ConnectionString);
        return conn.ExecuteScalar<string>("SELECT Status FROM Bookings WHERE Id = @bookingId", new { bookingId }) ?? "";
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        if (_sms != null) await _sms.DisposeAsync();
        try { File.Delete(_dbPath); } catch (IOException) { }
    }
}
