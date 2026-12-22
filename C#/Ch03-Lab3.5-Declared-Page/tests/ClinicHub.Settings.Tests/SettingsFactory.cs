using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ClinicHub.Settings.Tests;

public sealed class SettingsFactory : WebApplicationFactory<Program>
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"settings-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Settings", $"Data Source={_dbPath};Pooling=False");
        builder.UseEnvironment("Testing");
    }

    public HttpClient As(string role, int chain = 1)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add("X-Chain", chain.ToString());
        client.DefaultRequestHeaders.Add("X-Role", role);
        return client;
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        try { File.Delete(_dbPath); } catch (IOException) { }
    }
}
