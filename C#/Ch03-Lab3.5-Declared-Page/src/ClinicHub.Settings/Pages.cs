using Attritect.Abstractions;

namespace ClinicHub.Settings;

// Declared Pages (Book Chapter 3), run by Attritect (attritect.io).

[CrudPage("clinics", Entity = typeof(Clinic), Title = "Clinics", ItemTitle = "Clinic",
    Group = "Settings", DefaultSort = "Name", LookupText = "Name", Permission = "clinics")]
public class ClinicModel
{
    public int Id { get; set; }

    [Grid(Sortable = true), Field, Search(Op.Contains)]
    [System.ComponentModel.DataAnnotations.Required, SafeText(100), Unique]
    public string Name { get; set; } = "";
}

// The book's example: ClinicHub's insurance companies screen.
[CrudPage("insurance-companies", Entity = typeof(InsuranceCompany),
    Title = "Insurance companies", ItemTitle = "Insurance company",
    Group = "Settings", DefaultSort = "Name", Permission = "insurance")]
public class InsuranceCompanyModel
{
    public int Id { get; set; }

    [Grid(Title = "Name", Sortable = true, Order = 1)]
    [Field(Label = "Name", Order = 1)]
    [System.ComponentModel.DataAnnotations.Required, SafeText(100), Unique]
    [Search(Op.Contains)]
    public string Name { get; set; } = "";

    [Grid(Title = "Approval needed", Order = 2)]
    [Field(Label = "Requires pre-approval", Order = 2)]
    public bool RequiresApproval { get; set; }
}

// Lab 3.5, step 1: declare the Rooms screen here, as RoomModel, on the Room table.
// Page id "rooms", permission "rooms". RoomsScreenTests tells you when it behaves as the lab asks.
