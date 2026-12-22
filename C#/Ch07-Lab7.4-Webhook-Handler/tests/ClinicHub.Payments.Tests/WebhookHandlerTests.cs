using System.Text.Json;

namespace ClinicHub.Payments.Tests;

/// <summary>Decision note 22's rules. These fail until the handler is written.</summary>
public sealed class WebhookHandlerTests : IDisposable
{
    private const string Secret = "whsec_lab_only";
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"payments-{Guid.NewGuid():N}.db");
    private readonly PaymentsDb _db;
    private readonly WebhookHandler _handler;

    public WebhookHandlerTests()
    {
        _db = new PaymentsDb(_path);
        _db.Create();
        _db.AddAttempt("pa_1", AttemptState.Submitted);
        _handler = new WebhookHandler(_db, Secret);
    }

    public void Dispose() { try { File.Delete(_path); } catch (IOException) { } }

    private Task<WebhookOutcome> Deliver(string eventId, string type, string? signWith = Secret)
    {
        var body = JsonSerializer.Serialize(new { id = eventId, type, attemptId = "pa_1" });
        return _handler.HandleAsync(body, PayRiverSignature.Sign(body, signWith ?? ""));
    }

    [Fact]
    public async Task An_event_with_a_bad_signature_changes_nothing()
    {
        Assert.Equal(WebhookOutcome.Rejected, await Deliver("ev_1", "charge.succeeded", signWith: "not-the-secret"));
        Assert.Equal(AttemptState.Submitted, _db.StateOf("pa_1"));
    }

    [Fact]
    public async Task A_success_moves_the_attempt_forward()
    {
        Assert.Equal(WebhookOutcome.Applied, await Deliver("ev_1", "charge.succeeded"));
        Assert.Equal(AttemptState.Succeeded, _db.StateOf("pa_1"));
    }

    [Fact]
    public async Task The_same_event_delivered_twice_is_handled_once()
    {
        await Deliver("ev_1", "charge.succeeded");
        Assert.Equal(WebhookOutcome.IgnoredRepeat, await Deliver("ev_1", "charge.succeeded"));
        Assert.Equal(AttemptState.Succeeded, _db.StateOf("pa_1"));
    }

    [Fact]
    public async Task A_refund_after_a_success_is_applied()
    {
        await Deliver("ev_1", "charge.succeeded");
        Assert.Equal(WebhookOutcome.Applied, await Deliver("ev_2", "charge.refunded"));
        Assert.Equal(AttemptState.Refunded, _db.StateOf("pa_1"));
    }

    [Fact]
    public async Task An_event_that_would_move_the_attempt_backward_is_raised_for_review()
    {
        await Deliver("ev_1", "charge.succeeded");
        await Deliver("ev_2", "charge.refunded");

        Assert.Equal(WebhookOutcome.RaisedForReview, await Deliver("ev_3", "charge.succeeded"));
        Assert.Equal(AttemptState.Refunded, _db.StateOf("pa_1"));
        Assert.Equal(1, _db.ReviewsFor("pa_1"));
    }
}
