namespace ClinicHub.Payments;

/// <summary>A webhook event as PayRiver sends it, for example {"id":"ev_101","type":"charge.succeeded","attemptId":"pa_1"}.</summary>
public sealed record PayRiverEvent(string Id, string Type, string AttemptId);

public enum WebhookOutcome { Applied, IgnoredRepeat, RaisedForReview, Rejected }

/// <summary>
/// Lab 7.4, step 3. Follow decision note 22: verify the signature; check and record the event id in the same
/// transaction as the effect; move a payment attempt only forward; raise anything that would move it backward for
/// review. Event types you will meet: charge.succeeded, charge.failed, charge.refunded.
/// </summary>
public sealed class WebhookHandler(PaymentsDb db, string signingSecret)
{
    private readonly PaymentsDb _db = db;
    private readonly string _signingSecret = signingSecret;

    /// <param name="rawBody">The request body exactly as received (the signature covers these bytes).</param>
    /// <param name="signatureHeader">The PayRiver-Signature header.</param>
    public Task<WebhookOutcome> HandleAsync(string rawBody, string signatureHeader) =>
        throw new NotImplementedException("Lab 7.4: write the handler");
}
