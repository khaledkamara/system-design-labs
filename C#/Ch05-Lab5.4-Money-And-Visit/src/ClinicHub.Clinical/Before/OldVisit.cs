namespace ClinicHub.Clinical.Before;

// Part B: the first version of a visit, as the workbook prints it (renamed OldVisit so it can sit next to yours).
// Find at least four problems. The two stubs below only exist so it compiles.

public class OldVisit
{
    public Guid Id { get; set; }
    public Booking Booking { get; set; } = new(); // the Scheduling booking
    public Guid PatientId { get; set; }
    public string Status { get; set; } = "Open";
    public List<Procedure> Procedures { get; set; } = new();
    public decimal TotalPrice { get; set; }
    public DateTime ServiceDate { get; set; }
}

public class Booking { public int Id { get; set; } public string Status { get; set; } = ""; }
public record Procedure(string Code);

// elsewhere, in a controller:
//     visit.Procedures.Add(new Procedure("97110"));
//     visit.Status = "Completed";
//     _db.SaveChanges();
