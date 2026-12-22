using Microsoft.EntityFrameworkCore;

namespace ClinicHub.Api.Data;

public class ClinicHubDb(DbContextOptions<ClinicHubDb> options) : DbContext(options)
{
    public DbSet<Chain> Chains => Set<Chain>();
    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<InsuranceCompany> InsuranceCompanies => Set<InsuranceCompany>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        // Table names match the inline SQL in the old controllers.
        model.Entity<Session>().ToTable("Sessions");
        model.Entity<Booking>().ToTable("Bookings");
    }
}

public static class Seed
{
    public const int NileCare = 1;
    public const int Rahma = 2;

    /// <summary>A small, fixed data set so every reader sees the same numbers.</summary>
    public static void Run(ClinicHubDb db, DateTime nowUtc)
    {
        if (db.Chains.Any()) return;

        db.Chains.AddRange(new Chain { Id = NileCare, Name = "Nile Care" }, new Chain { Id = Rahma, Name = "Rahma" });
        db.Clinics.AddRange(
            new Clinic { Id = 1, ChainId = NileCare, Name = "Nile Care Smouha", City = "Alexandria" },
            new Clinic { Id = 2, ChainId = NileCare, Name = "Nile Care Dokki", City = "Giza" },
            new Clinic { Id = 3, ChainId = Rahma, Name = "Rahma Heliopolis", City = "Cairo" });
        db.Doctors.AddRange(
            new Doctor { Id = 1, ChainId = NileCare, ClinicId = 1, FullName = "Dr. Hany Fawzy", Specialty = "Physiotherapy" },
            new Doctor { Id = 2, ChainId = NileCare, ClinicId = 2, FullName = "Dr. Salma Adel", Specialty = "Dermatology" },
            new Doctor { Id = 3, ChainId = Rahma, ClinicId = 3, FullName = "Dr. Omar Nabil", Specialty = "Pediatrics" });
        db.InsuranceCompanies.AddRange(
            new InsuranceCompany { Id = 1, ChainId = NileCare, Name = "Misr Health", RequiresApproval = true },
            new InsuranceCompany { Id = 2, ChainId = NileCare, Name = "Delta Care", RequiresApproval = false },
            new InsuranceCompany { Id = 3, ChainId = Rahma, Name = "Cairo Medical", RequiresApproval = true });
        db.Patients.AddRange(
            new Patient { Id = 1, ChainId = NileCare, FullName = "Mariam Hassan", Phone = "+201000000001" },
            new Patient { Id = 2, ChainId = NileCare, FullName = "Youssef Ali", Phone = "+201000000002" },
            new Patient { Id = 3, ChainId = Rahma, FullName = "Nour Ibrahim", Phone = "+201000000003" });

        var tomorrow = nowUtc.Date.AddDays(1);
        db.Sessions.AddRange(
            new Session { Id = 1, ChainId = NileCare, DoctorId = 1, StartUtc = tomorrow.AddHours(8.5), Minutes = 30, Capacity = 1 },
            new Session { Id = 2, ChainId = NileCare, DoctorId = 1, StartUtc = tomorrow.AddHours(9), Minutes = 30, Capacity = 1 },
            new Session { Id = 3, ChainId = NileCare, DoctorId = 2, StartUtc = tomorrow.AddHours(10), Minutes = 60, Capacity = 4 },
            new Session { Id = 4, ChainId = Rahma, DoctorId = 3, StartUtc = tomorrow.AddHours(7), Minutes = 30, Capacity = 1 });
        db.SaveChanges();
    }
}
