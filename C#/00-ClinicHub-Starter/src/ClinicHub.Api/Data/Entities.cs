namespace ClinicHub.Api.Data;

// ClinicHub as the book finds it in Chapter 1: one application, one database.
// ChainId is the clinic chain (Nile Care, Rahma, ...). A user of one chain must never see another chain's data.

public class Chain
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class Clinic
{
    public int Id { get; set; }
    public int ChainId { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";
}

public class Doctor
{
    public int Id { get; set; }
    public int ChainId { get; set; }
    public int ClinicId { get; set; }
    public string FullName { get; set; } = "";
    public string Specialty { get; set; } = "";
}

public class InsuranceCompany
{
    public int Id { get; set; }
    public int ChainId { get; set; }
    public string Name { get; set; } = "";
    public bool RequiresApproval { get; set; }
}

public class Patient
{
    public int Id { get; set; }
    public int ChainId { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
}

/// <summary>A doctor's block of time that patients book into.</summary>
public class Session
{
    public int Id { get; set; }
    public int ChainId { get; set; }
    public int DoctorId { get; set; }
    public DateTime StartUtc { get; set; }
    public int Minutes { get; set; }
    public int Capacity { get; set; }
}

public class Booking
{
    public int Id { get; set; }
    public int ChainId { get; set; }
    public int SessionId { get; set; }
    public int PatientId { get; set; }
    public DateTime StartUtc { get; set; }
    public string Status { get; set; } = "Booked";   // Booked, Cancelled, NoShow, CheckedIn
}
