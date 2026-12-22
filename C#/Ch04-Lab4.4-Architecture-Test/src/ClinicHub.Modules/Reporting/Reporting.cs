using ClinicHub.Billing.Internal;

namespace ClinicHub.Reporting.Internal
{
    public sealed class MonthlyRevenueQuery
    {
        public decimal Total(IEnumerable<InvoiceEntity> invoices, int clinicId, int year, int month) =>
            invoices.Where(i => i.ClinicId == clinicId && i.PaidOn is { } d && d.Year == year && d.Month == month)
                    .Sum(i => i.Amount);
    }
}
