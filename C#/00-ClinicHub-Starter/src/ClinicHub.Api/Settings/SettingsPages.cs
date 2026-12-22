using System.ComponentModel.DataAnnotations;
using Attritect.Abstractions;
using ClinicHub.Api.Data;

namespace ClinicHub.Api.Settings;

// ClinicHub's simple settings screens, declared with Attritect (attritect.io), the Declared Page engine from
// Book Chapter 3. Each class is a whole screen: list, search, sort, create, update, delete and a schema for the UI.
// There is no ChainId here: the engine stamps and filters it on every read and write (see Program.cs).

[CrudPage("clinics", Entity = typeof(Clinic), Title = "Clinics", ItemTitle = "Clinic",
    Group = "Settings", DefaultSort = "Name", LookupText = "Name", Permission = "clinics")]
public class ClinicModel
{
    public int Id { get; set; }

    [Grid(Sortable = true, Order = 1), Field(Order = 1), Search(Op.Contains)]
    [Required, SafeText(100), Unique]
    public string Name { get; set; } = "";

    [Grid(Sortable = true, Order = 2), Field(Order = 2), Search(Op.Eq)]
    [Required, SafeText(60)]
    public string City { get; set; } = "";
}

[CrudPage("doctors", Entity = typeof(Doctor), Title = "Doctors", ItemTitle = "Doctor",
    Group = "Settings", DefaultSort = "FullName", LookupText = "FullName", Permission = "doctors")]
public class DoctorModel
{
    public int Id { get; set; }

    [Grid(Title = "Name", Sortable = true, Order = 1), Field(Label = "Name", Order = 1), Search(Op.Contains)]
    [Required, SafeText(100)]
    public string FullName { get; set; } = "";

    [Grid(Sortable = true, Order = 2), Field(Order = 2), Search(Op.Eq)]
    [Required, SafeText(60)]
    public string Specialty { get; set; } = "";

    [Grid(Title = "Clinic", Order = 3), Field(Label = "Clinic", Order = 3), Required]
    [Lookup(typeof(ClinicModel))]
    public int ClinicId { get; set; }
}

[CrudPage("insurance-companies", Entity = typeof(InsuranceCompany),
    Title = "Insurance companies", ItemTitle = "Insurance company",
    Group = "Settings", DefaultSort = "Name", Permission = "insurance")]
public class InsuranceCompanyModel
{
    public int Id { get; set; }

    [Grid(Title = "Name", Sortable = true, Order = 1)]
    [Field(Label = "Name", Order = 1)]
    [Required, SafeText(100), Unique]
    [Search(Op.Contains)]
    public string Name { get; set; } = "";

    [Grid(Title = "Approval needed", Order = 2)]
    [Field(Label = "Requires pre-approval", Order = 2)]
    public bool RequiresApproval { get; set; }
}
