namespace ClinicHub.Scheduling.Api;

// Two tenants: 1 is Nile Care, 2 is Rahma. In-memory data, so the lab is about the checks, not the storage.

public sealed record Clinic(int Id, int TenantId, string Name);
public sealed record Patient(int Id, int TenantId, string FullName, string NationalId, string? UserId);
public sealed record Appointment(int Id, int TenantId, int ClinicId, int PatientId, DateTimeOffset StartsAt)
{
    public string Status { get; set; } = "Booked";
}
public sealed record Export(int Id, int TenantId, string CreatedBy, string FileName, string Content);

public sealed class Store
{
    public List<Clinic> Clinics { get; } =
    [
        new(12, 1, "Nile Care Smouha"),
        new(13, 1, "Nile Care Dokki"),
        new(21, 2, "Rahma Heliopolis"),
    ];

    public List<Patient> Patients { get; } =
    [
        new(501, 1, "Mariam Hassan", "29001011234567", "pt_mariam"),
        new(502, 1, "Youssef Ali", "28505051234567", "pt_youssef"),
        new(601, 2, "Nour Ibrahim", "29512121234567", "pt_nour"),
    ];

    public List<Appointment> Appointments { get; } =
    [
        new(9001, 1, 12, 501, new DateTimeOffset(2026, 12, 23, 10, 30, 0, TimeSpan.FromHours(2))),
        new(9002, 1, 12, 502, new DateTimeOffset(2026, 12, 23, 11, 0, 0, TimeSpan.FromHours(2))),
        new(9101, 2, 21, 601, new DateTimeOffset(2026, 12, 23, 9, 0, 0, TimeSpan.FromHours(2))),
    ];

    public List<Export> Exports { get; } =
    [
        new(1, 1, "nc_manager", "nile-care-revenue-nov.csv", "clinic,revenue\nSmouha,412000"),
        new(2, 2, "rh_manager", "rahma-revenue-nov.csv", "clinic,revenue\nHeliopolis,388000"),
        new(3, 1, "nc_reception", "nile-care-patients.csv", "name,phone\nMariam Hassan,+201000000001"),
    ];

    public Dictionary<string, string> AdminSettings { get; } = new()
    {
        ["smsProviderApiKey"] = "lab-only-not-a-real-key",
        ["maintenanceMode"] = "off",
    };
}
