using System.Net;

namespace ClinicHub.Cancel.Tests;

/// <summary>
/// Step 1 of the lab: describe what the old Cancel action does TODAY, right or wrong, before you move it.
/// One example is written for you. Add three to five more, including one at the edge of the no-show window.
/// Keep them passing while you refactor: they are your safety net.
/// </summary>
public class CharacterisationTests(OldControllerFixture app) : IClassFixture<OldControllerFixture>
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    [Fact]
    public async Task Cancelling_an_unknown_booking_returns_404()
    {
        using var response = await app.CreateClient().PostAsync("/bookings/cancel/999999", null, Ct);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // Tools you have: app.SeedBooking(chainId, startUtc, status), app.StatusOf(id), app.SmsTexts.
    // Nile Care is chain 1. Times are UTC.
}
