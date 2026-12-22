using Microsoft.Data.Sqlite;

namespace ClinicHub.History;

/// <summary>
/// Fills the database: 40 clinicians, 400 patients and about 40,000 visits. Patient 7 is the slow case: 120 visits
/// in the last two years (and 30 much older ones). The real table has 14 million rows; the shape is what matters.
/// </summary>
public static class SeedData
{
    public const int SlowPatient = 7;

    public static void Create(string path, DateTime today)
    {
        File.Delete(path);
        using (var db = ClinicalDb.Open(path, new QueryLog())) db.Database.EnsureCreated();

        using var conn = new SqliteConnection($"Data Source={path};Pooling=False");
        conn.Open();
        using var tx = conn.BeginTransaction();
        var random = new Random(42);

        Exec(conn, tx, "INSERT INTO Clinicians (Id, FullName) VALUES ($a, $b)",
            Enumerable.Range(1, 40).Select(i => new object[] { i, $"Dr. Clinician {i}" }));

        var visits = new List<object[]>();
        var visitId = 0;
        void AddVisit(int patient, DateTime date) =>
            visits.Add([++visitId, patient, random.Next(1, 41), date.ToString("yyyy-MM-dd HH:mm:ss"), new string('n', 400)]);

        for (var i = 0; i < 120; i++) AddVisit(SlowPatient, today.AddDays(-(i * 5 + 1)));       // within the last ~20 months
        for (var i = 0; i < 30; i++) AddVisit(SlowPatient, today.AddYears(-4).AddDays(-i * 7));  // long ago
        for (var p = 1; p <= 400; p++)
            if (p != SlowPatient)
                for (var i = 0; i < 100; i++) AddVisit(p, today.AddDays(-random.Next(1, 1500)));

        Exec(conn, tx, "INSERT INTO Visits (Id, PatientId, ClinicianId, ServiceDate, Notes) VALUES ($a, $b, $c, $d, $e)", visits);

        var codes = new[] { "97110", "97124", "97140", "97530", "99213" };
        var procedures = new List<object[]>();
        var procedureId = 0;
        foreach (var v in visits)
            for (var k = 0; k < 1 + (int)v[0] % 3; k++)
                procedures.Add([++procedureId, v[0], codes[random.Next(codes.Length)]]);
        Exec(conn, tx, "INSERT INTO Procedures (Id, VisitId, Code) VALUES ($a, $b, $c)", procedures);

        tx.Commit();
    }

    private static void Exec(SqliteConnection conn, SqliteTransaction tx, string sql, IEnumerable<object[]> rows)
    {
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = sql;
        var names = new[] { "$a", "$b", "$c", "$d", "$e" };
        SqliteParameter[]? ps = null;
        foreach (var row in rows)
        {
            ps ??= row.Select((_, i) => cmd.Parameters.Add(names[i], SqliteType.Text)).ToArray();
            for (var i = 0; i < row.Length; i++) ps[i].Value = row[i];
            cmd.ExecuteNonQuery();
        }
    }
}
