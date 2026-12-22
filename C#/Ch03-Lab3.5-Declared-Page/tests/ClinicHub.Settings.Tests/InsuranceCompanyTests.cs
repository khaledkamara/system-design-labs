using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ClinicHub.Settings.Tests;

/// <summary>The book's example screen. These pass from the start: read them to see what the engine does for you.</summary>
public class InsuranceCompanyTests(SettingsFactory app) : IClassFixture<SettingsFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Names_are_unique_within_a_chain_but_not_across_chains()
    {
        using var first = await app.As("manager", chain: 1).PostAsJsonAsync("/api/crud/insurance-companies", new { name = "Allianz Egypt" }, Ct);
        using var again = await app.As("manager", chain: 1).PostAsJsonAsync("/api/crud/insurance-companies", new { name = "Allianz Egypt" }, Ct);
        using var otherChain = await app.As("manager", chain: 2).PostAsJsonAsync("/api/crud/insurance-companies", new { name = "Allianz Egypt" }, Ct);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
        Assert.Equal(HttpStatusCode.Created, otherChain.StatusCode);
    }

    [Fact]
    public async Task A_posted_chain_id_is_ignored()
    {
        // Over-posting: Rahma tries to create a row inside Nile Care. Only [Field] properties are written.
        using var created = await app.As("manager", chain: 2).PostAsJsonAsync("/api/crud/insurance-companies",
            new { name = "Sneaky Insurer", chainId = 1 }, Ct);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var nileCare = await app.As("manager", chain: 1).GetFromJsonAsync<JsonElement>("/api/crud/insurance-companies?f.name=Sneaky", Ct);
        Assert.Equal(0, nileCare.GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task A_receptionist_may_look_but_not_change()
    {
        using var list = await app.As("receptionist").GetAsync("/api/crud/insurance-companies", Ct);
        using var create = await app.As("receptionist").PostAsJsonAsync("/api/crud/insurance-companies", new { name = "Nope" }, Ct);

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
    }
}
