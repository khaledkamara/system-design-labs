namespace ClinicHub.PartnerApi.Tests;

/// <summary>
/// A fake PayRiver that, like the real one, charges once per idempotency key. This time it charges the card and then
/// times out on the reply, once.
/// </summary>
public sealed class SlowPayRiver : IPayRiver
{
    private readonly Dictionary<Guid, ChargeResult> _charges = [];
    private int _timeoutsLeft = 1;
    public int CardsCharged => _charges.Count;

    public Task<ChargeResult> ChargeAsync(ChargeRequest request, CancellationToken ct)
    {
        if (!_charges.TryGetValue(request.IdempotencyKey, out var result))
            _charges[request.IdempotencyKey] = result = new ChargeResult($"ch_{_charges.Count + 1}");
        if (_timeoutsLeft-- > 0) throw new TimeoutException();
        return Task.FromResult(result);
    }
}

/// <summary>Part B. Fails until the bug in PaymentService's retry loop is fixed.</summary>
public class RetryLoopTests
{
    [Fact]
    public async Task A_timeout_after_the_charge_does_not_charge_the_patient_twice()
    {
        var payRiver = new SlowPayRiver();
        var result = await new PaymentService(payRiver).ChargeForAsync(new Booking(42, 350m), TestContext.Current.CancellationToken);

        Assert.NotNull(result);
        Assert.Equal(1, payRiver.CardsCharged);
    }
}
