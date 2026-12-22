using ClinicHub.Shared.Helpers;

namespace ClinicHub.Scheduling.Contracts
{
    public interface IScheduling
    {
        Task<Guid> BookAsync(int sessionId, int patientId, CancellationToken ct);
    }

    public sealed record AppointmentBooked(Guid AppointmentId, int ClinicId, int PatientId, DateTimeOffset StartsAt);
}

namespace ClinicHub.Scheduling.Internal
{
    public sealed class VisitLengthRules
    {
        public int MinutesFor(Guid appointmentId) => 30;
    }

    public sealed class BookAppointment(PriceFormatter prices)
    {
        private readonly PriceFormatter _prices = prices;

        public string ConfirmationText(decimal price) => $"Booked. You will pay {_prices.Format(price)} at the clinic.";
    }
}
