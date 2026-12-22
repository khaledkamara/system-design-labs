using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ClinicHub.Settings.Tests;

/// <summary>
/// The Rooms screen as the lab describes it. These FAIL until you declare RoomModel in Pages.cs (step 1).
/// They test behaviour through the HTTP API, so any declaration that behaves right passes.
/// </summary>
public class RoomsScreenTests(SettingsFactory app) : IClassFixture<SettingsFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_manager_can_add_a_room()
    {
        using var created = await app.As("manager").PostAsJsonAsync("/api/crud/rooms",
            new { clinicId = 1, name = "Room 1", floor = 0, hasUltrasound = true }, Ct);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
    }

    [Fact]
    public async Task A_room_needs_a_name_of_at_most_50_characters()
    {
        using var noName = await app.As("manager").PostAsJsonAsync("/api/crud/rooms", new { clinicId = 1, floor = 1 }, Ct);
        using var tooLong = await app.As("manager").PostAsJsonAsync("/api/crud/rooms",
            new { clinicId = 1, name = new string('x', 51), floor = 1 }, Ct);

        Assert.Equal(HttpStatusCode.BadRequest, noName.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, tooLong.StatusCode);
    }

    [Fact]
    public async Task Two_rooms_in_one_clinic_cannot_share_a_name()
    {
        using var first = await app.As("manager").PostAsJsonAsync("/api/crud/rooms", new { clinicId = 2, name = "Scan room", floor = 2 }, Ct);
        using var again = await app.As("manager").PostAsJsonAsync("/api/crud/rooms", new { clinicId = 2, name = "Scan room", floor = 3 }, Ct);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
    }

    [Fact]
    public async Task Receptionists_search_by_name_and_sort_by_floor_but_cannot_edit()
    {
        foreach (var (name, floor) in new[] { ("Blue room", 3), ("Blue corner", 1), ("Red room", 0) })
            (await app.As("manager").PostAsJsonAsync("/api/crud/rooms", new { clinicId = 1, name, floor }, Ct)).Dispose();

        var found = await app.As("receptionist").GetFromJsonAsync<JsonElement>("/api/crud/rooms?f.name=Blue&sort=floor:asc", Ct);
        var floors = found.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("floor").GetInt32()).ToList();
        Assert.Equal([1, 3], floors);

        using var create = await app.As("receptionist").PostAsJsonAsync("/api/crud/rooms", new { clinicId = 1, name = "Mine", floor = 1 }, Ct);
        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
    }

    [Fact]
    public async Task Another_chain_never_sees_the_rooms()
    {
        (await app.As("manager", chain: 1).PostAsJsonAsync("/api/crud/rooms", new { clinicId = 1, name = "Private room", floor = 4 }, Ct)).Dispose();

        var rahma = await app.As("manager", chain: 2).GetFromJsonAsync<JsonElement>("/api/crud/rooms?f.name=Private", Ct);
        Assert.Equal(0, rahma.GetProperty("total").GetInt32());
    }
}
