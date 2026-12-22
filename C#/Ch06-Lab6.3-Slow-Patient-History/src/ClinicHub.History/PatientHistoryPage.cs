using Microsoft.EntityFrameworkCore;

namespace ClinicHub.History;

public sealed record HistoryRow(DateTime ServiceDate, string Clinician, List<string> ProcedureCodes);

/// <summary>
/// The "Patient history" page, as the workbook prints it (Lab 6.3). Rewrite LoadAsync as one projection with a
/// sargable condition. The rows it returns must stay the same.
/// </summary>
public sealed class PatientHistoryPage(ClinicalDb db)
{
    private readonly ClinicalDb _db = db;

    public async Task<List<HistoryRow>> LoadAsync(int patientId)
    {
        var rows = new List<HistoryRow>();

        var visits = await _db.Visits
            .Where(v => v.PatientId == patientId
                     && v.ServiceDate.Year >= DateTime.Today.Year - 2)
            .OrderByDescending(v => v.ServiceDate)
            .ToListAsync();

        foreach (var v in visits)
        {
            rows.Add(new HistoryRow(
                v.ServiceDate,
                v.Clinician.FullName,                       // lazy loading
                v.Procedures.Select(p => p.Code).ToList()   // lazy loading
            ));
        }

        return rows;
    }
}
