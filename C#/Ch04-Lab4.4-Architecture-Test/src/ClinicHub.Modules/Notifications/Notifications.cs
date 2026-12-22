using ClinicHub.Patients.Internal;

namespace ClinicHub.Notifications.Contracts
{
    public interface INotifications
    {
        Task SendReminderAsync(Guid appointmentId, CancellationToken ct);
    }
}

namespace ClinicHub.Notifications.Internal
{
    /// <summary>Sends tomorrow's reminders. Finds the patient's phone number.</summary>
    public sealed class ReminderJob(PatientsDbContext patients)
    {
        private readonly PatientsDbContext _patients = patients;

        public string? PhoneOf(int patientId) => _patients.Phones.GetValueOrDefault(patientId);
    }
}
