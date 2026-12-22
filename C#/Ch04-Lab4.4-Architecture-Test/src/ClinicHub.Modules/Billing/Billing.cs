using ClinicHub.Scheduling.Internal;

namespace ClinicHub.Billing.Contracts
{
    public interface IBilling
    {
        Task<decimal> TotalForVisitAsync(Guid visitId, CancellationToken ct);
    }

    public sealed record InvoicePaid(Guid InvoiceId, int ClinicId, decimal Amount, DateOnly PaidOn);
}

namespace ClinicHub.Billing.Internal
{
    public sealed class InvoiceEntity
    {
        public Guid Id { get; set; }
        public int ClinicId { get; set; }
        public decimal Amount { get; set; }
        public DateOnly? PaidOn { get; set; }
    }

    /// <summary>Prices a claim. Needs to know how long the visit was.</summary>
    public sealed class ClaimCalculator(VisitLengthRules visitLength)
    {
        private readonly VisitLengthRules _visitLength = visitLength;

        public decimal PriceFor(Guid appointmentId, decimal pricePerHour) =>
            pricePerHour * _visitLength.MinutesFor(appointmentId) / 60m;
    }
}
