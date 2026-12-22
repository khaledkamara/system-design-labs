using Microsoft.EntityFrameworkCore;

namespace ClinicHub.Settings;

// The tables. ChainId is the clinic chain (the tenant); the engine fills and filters it, so pages never mention it.

public class Clinic
{
    public int Id { get; set; }
    public int ChainId { get; set; }
    public string Name { get; set; } = "";
}

public class InsuranceCompany
{
    public int Id { get; set; }
    public int ChainId { get; set; }
    public string Name { get; set; } = "";
    public bool RequiresApproval { get; set; }
}

/// <summary>The table behind the Rooms screen you will declare.</summary>
public class Room
{
    public int Id { get; set; }
    public int ChainId { get; set; }
    public int ClinicId { get; set; }
    public string Name { get; set; } = "";
    public int Floor { get; set; }
    public bool HasUltrasound { get; set; }
}

public class SettingsDb(DbContextOptions<SettingsDb> options) : DbContext(options)
{
    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<InsuranceCompany> InsuranceCompanies => Set<InsuranceCompany>();
    public DbSet<Room> Rooms => Set<Room>();
}
