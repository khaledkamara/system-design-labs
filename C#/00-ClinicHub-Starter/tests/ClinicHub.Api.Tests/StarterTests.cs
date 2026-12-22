using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ClinicHub.Api.Tests;

/// <summary>Runs ClinicHub on a fresh SQLite file, with a fast SMS provider that never fails.</summary>
public sealed class ClinicHubFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"clinichub-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:ClinicHub", $"Data Source={_dbPath};Pooling=False");
        builder.UseSetting("Sms:MinDelayMs", "1");
        builder.UseSetting("Sms:MaxDelayMs", "2");
        builder.UseSetting("Sms:FailureRate", "0");
        builder.UseEnvironment("Testing");
    }

    public HttpClient ClientFor(int chain)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add("X-Chain", chain.ToString());
        return client;
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        try { File.Delete(_dbPath); } catch (IOException) { }
    }
}

/// <summary>What the starter promises. These pass from the start; the labs build on them.</summary>
public class StarterTests(ClinicHubFactory factory) : IClassFixture<ClinicHubFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Booking_returns_the_time_of_every_hop()
    {
        var client = factory.ClientFor(1);
        using var response = await client.PostAsJsonAsync("/api/bookings", new { sessionId = 3, patientId = 1 }, Ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var timing = string.Join(",", response.Headers.GetValues("Server-Timing"));
        Assert.Contains("db: insert booking", timing);
        Assert.Contains("sms: send confirmation", timing);
    }

    [Fact]
    public async Task A_full_session_is_refused()
    {
        var client = factory.ClientFor(1);
        using var first = await client.PostAsJsonAsync("/api/bookings", new { sessionId = 2, patientId = 1 }, Ct);
        using var second = await client.PostAsJsonAsync("/api/bookings", new { sessionId = 2, patientId = 2 }, Ct);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task A_settings_screen_shows_only_the_callers_chain()
    {
        var nileCare = await factory.ClientFor(1).GetFromJsonAsync<JsonElement>("/api/crud/insurance-companies", Ct);
        var names = nileCare.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("name").GetString());
        Assert.Equal(["Delta Care", "Misr Health"], names);

        // Rahma asks for Nile Care's insurer by id: the engine answers 404, so it doesn't even reveal it exists.
        using var other = await factory.ClientFor(2).GetAsync("/api/crud/insurance-companies/1", Ct);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }
}
