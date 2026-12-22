namespace ClinicHub.PartnerApi;

// Lab 7.2, Part B: the retry loop from the workbook, around a payment provider that honours idempotency keys.

public sealed record ChargeRequest(Guid IdempotencyKey, int BookingId, decimal Amount);
public sealed record ChargeResult(string ChargeId);

public interface IPayRiver
{
    Task<ChargeResult> ChargeAsync(ChargeRequest request, CancellationToken ct);
}

public sealed record Booking(int Id, decimal Price);

public sealed class PaymentService(IPayRiver payRiver)
{
    private readonly IPayRiver _payRiver = payRiver;

    public async Task<ChargeResult?> ChargeForAsync(Booking booking, CancellationToken ct)
    {
        for (var attempt = 1; attempt <= 3; attempt++)
        {
            var request = new ChargeRequest(
                IdempotencyKey: Guid.NewGuid(),
                BookingId: booking.Id,
                Amount: booking.Price);
            try { return await _payRiver.ChargeAsync(request, ct); }
            catch (TimeoutException) { await Task.Delay(500 * attempt, ct); }
        }
        return null;
    }
}
