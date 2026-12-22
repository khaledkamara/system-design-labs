namespace ClinicHub.Patients.Contracts
{
    public interface IPatients
    {
        Task<PatientContact?> ContactOfAsync(int patientId, CancellationToken ct);
    }

    public sealed record PatientContact(int PatientId, string Phone, string PreferredLanguage);
}

namespace ClinicHub.Patients.Internal
{
    /// <summary>Stands in for the Patients module's EF Core context: its tables.</summary>
    public sealed class PatientsDbContext
    {
        public Dictionary<int, string> Phones { get; } = new() { [1] = "+201000000001" };
    }
}
