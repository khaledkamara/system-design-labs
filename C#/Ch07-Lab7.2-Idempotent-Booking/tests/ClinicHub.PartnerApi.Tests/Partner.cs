using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ClinicHub.PartnerApi.Tests;

public sealed class PartnerApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"partner-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:PartnerApi", $"Data Source={_dbPath};Pooling=False");
        builder.UseEnvironment("Testing");
    }

    /// <summary>A partner whose network loses the reply to the first <paramref name="lostReplies"/> requests.</summary>
    public PartnerSoftware Partner(int lostReplies) =>
        new(CreateDefaultClient(new LosesReplies(lostReplies)));

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        try { File.Delete(_dbPath); } catch (IOException) { }
    }
}

/// <summary>The request reaches ClinicHub and is handled, but the reply never comes back to the partner.</summary>
public sealed class LosesReplies(int count) : DelegatingHandler
{
    private int _left = count;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var response = await base.SendAsync(request, ct);
        if (Interlocked.Decrement(ref _left) >= 0)
        {
            response.Dispose();
            throw new TimeoutException("The partner's network dropped the reply.");
        }
        return response;
    }
}

/// <summary>The partner call centre's software: it makes one key per booking and retries on a timeout.</summary>
public sealed class PartnerSoftware(HttpClient http)
{
    public HttpClient Http { get; } = http;

    public async Task<HttpResponseMessage> BookAsync(object body, string idempotencyKey, CancellationToken ct)
    {
        for (var attempt = 1; ; attempt++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "/bookings") { Content = JsonContent.Create(body) };
            request.Headers.Add("Idempotency-Key", idempotencyKey);
            try { return await Http.SendAsync(request, ct); }
            catch (TimeoutException) when (attempt < 4) { }
        }
    }
}
