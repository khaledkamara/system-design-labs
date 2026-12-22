namespace ClinicHub.History.Tests;

public sealed class SeededDatabase : IDisposable
{
    public string Path { get; } = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"history-{Guid.NewGuid():N}.db");
    public SeededDatabase() => SeedData.Create(Path, DateTime.Today);
    public void Dispose() { try { File.Delete(Path); } catch (IOException) { } }
}

public class PatientHistoryTests(SeededDatabase data) : IClassFixture<SeededDatabase>
{
    private async Task<(List<HistoryRow> Rows, QueryLog Log)> Load()
    {
        var log = new QueryLog();
        await using var db = ClinicalDb.Open(data.Path, log);
        var rows = await new PatientHistoryPage(db).LoadAsync(SeedData.SlowPatient);
        return (rows, log);
    }

    // Passes now. Must still pass after your rewrite: the page shows the same thing, only faster.
    [Fact]
    public async Task The_page_shows_the_last_two_years_newest_first_with_names_and_codes()
    {
        var (rows, _) = await Load();

        Assert.Equal(120, rows.Count);
        Assert.Equal(rows.OrderByDescending(r => r.ServiceDate).Select(r => r.ServiceDate), rows.Select(r => r.ServiceDate));
        Assert.All(rows, r => Assert.StartsWith("Dr. ", r.Clinician));
        Assert.All(rows, r => Assert.NotEmpty(r.ProcedureCodes));
        Assert.Equal(240, rows.Sum(r => r.ProcedureCodes.Count));
    }

    // Fails now. Step 3: one projection, so a handful of commands instead of one per visit.
    [Fact]
    public async Task The_page_sends_at_most_two_sql_commands()
    {
        var (_, log) = await Load();
        Assert.True(log.Commands.Count <= 2, $"The page sent {log.Commands.Count} SQL commands.");
    }

    // Fails now. Step 3: a condition the index can use, with no function wrapped around the column.
    [Fact]
    public async Task The_date_condition_is_sargable()
    {
        var (_, log) = await Load();
        Assert.DoesNotContain(log.Commands, sql => sql.Contains("strftime", StringComparison.OrdinalIgnoreCase));
    }
}
