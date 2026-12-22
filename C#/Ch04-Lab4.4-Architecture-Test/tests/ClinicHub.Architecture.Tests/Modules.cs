namespace ClinicHub.Architecture.Tests;

/// <summary>One business module: its namespace, and the namespace other modules must not use.</summary>
public sealed record Module(string Name, string Namespace, string InternalNamespace);

public static class Modules
{
    public static readonly Module[] All =
    [
        new("Billing", "ClinicHub.Billing", "ClinicHub.Billing.Internal"),
        new("Notifications", "ClinicHub.Notifications", "ClinicHub.Notifications.Internal"),
        new("Reporting", "ClinicHub.Reporting", "ClinicHub.Reporting.Internal"),
        new("Scheduling", "ClinicHub.Scheduling", "ClinicHub.Scheduling.Internal"),
        new("Clinics", "ClinicHub.Clinics", "ClinicHub.Clinics.Internal"),
        new("Patients", "ClinicHub.Patients", "ClinicHub.Patients.Internal"),
        new("Identity", "ClinicHub.Identity", "ClinicHub.Identity"),
        new("Shared", "ClinicHub.Shared", "ClinicHub.Shared"),
    ];
}
