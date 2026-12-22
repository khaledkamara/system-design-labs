using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace ClinicHub.PartnerApi.Tests;

/// <summary>Part A, made real. The first two fail until POST /bookings honours the Idempotency-Key header.</summary>
public class IdempotencyTests(PartnerApiFactory api) : IClassFixture<PartnerApiFactory>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private async Task<int> BookingsFor(int patientId) =>
        (await api.CreateClient().GetFromJsonAsync<JsonElement[]>($"/bookings?patientId={patientId}", Ct))!.Length;

    [Fact]
    public async Task A_retry_after_a_lost_reply_makes_one_booking()
    {
        var partner = api.Partner(lostReplies: 2);
        using var response = await partner.BookAsync(new { patientId = 101, slotId = 5 }, "nile-call-centre-0001", Ct);

        Assert.True(response.IsSuccessStatusCode);
        Assert.Equal(1, await BookingsFor(101));
    }

    [Fact]
    public async Task A_repeat_gets_the_same_booking_back()
    {
        var partner = api.Partner(lostReplies: 0);
        using var first = await partner.BookAsync(new { patientId = 102, slotId = 6 }, "nile-call-centre-0002", Ct);
        using var again = await partner.BookAsync(new { patientId = 102, slotId = 6 }, "nile-call-centre-0002", Ct);

        var a = await first.Content.ReadFromJsonAsync<JsonElement>(Ct);
        var b = await again.Content.ReadFromJsonAsync<JsonElement>(Ct);
        Assert.Equal(a.GetProperty("id").GetInt32(), b.GetProperty("id").GetInt32());
        Assert.Equal(1, await BookingsFor(102));
    }

    [Fact]
    public async Task The_same_key_with_a_different_booking_is_refused()
    {
        var partner = api.Partner(lostReplies: 0);
        using var first = await partner.BookAsync(new { patientId = 103, slotId = 7 }, "nile-call-centre-0003", Ct);
        using var other = await partner.BookAsync(new { patientId = 104, slotId = 8 }, "nile-call-centre-0003", Ct);

        Assert.True(first.IsSuccessStatusCode);
        Assert.InRange((int)other.StatusCode, 400, 499);   // which 4xx, and what the body says, is your design
        Assert.Equal(0, await BookingsFor(104));
    }

    [Fact]
    public async Task Different_keys_are_different_bookings()
    {
        var partner = api.Partner(lostReplies: 0);
        using var a = await partner.BookAsync(new { patientId = 105, slotId = 9 }, "nile-call-centre-0004", Ct);
        using var b = await partner.BookAsync(new { patientId = 105, slotId = 10 }, "nile-call-centre-0005", Ct);

        Assert.Equal(HttpStatusCode.Created, a.StatusCode);
        Assert.Equal(2, await BookingsFor(105));
    }
}
