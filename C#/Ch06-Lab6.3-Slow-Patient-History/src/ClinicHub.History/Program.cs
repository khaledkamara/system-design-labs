// Lab 6.3: load the slow patient's history and show what the page costs.
using System.Diagnostics;
using ClinicHub.History;
using Microsoft.Data.Sqlite;

var path = Path.Combine(Path.GetTempPath(), "patient-history.db");
if (!File.Exists(path) || args.Contains("--reseed"))
{
    Console.WriteLine("Creating the test database (about 40,000 visits)...");
    SeedData.Create(path, DateTime.Today);
}

await using (var warmUp = ClinicalDb.Open(path, new QueryLog()))
    await new PatientHistoryPage(warmUp).LoadAsync(SeedData.SlowPatient);

// A fresh context, as each web request would have.
var log = new QueryLog();
await using var db = ClinicalDb.Open(path, log);
var watch = Stopwatch.StartNew();
var rows = await new PatientHistoryPage(db).LoadAsync(SeedData.SlowPatient);
watch.Stop();

Console.WriteLine($"Rows: {rows.Count}   SQL commands sent: {log.Commands.Count}   Time: {watch.ElapsedMilliseconds} ms");
Console.WriteLine("\nFirst command:\n" + log.Commands.FirstOrDefault());

// How SQLite runs the first command. Look for "SCAN" (reads every row) or "USING INDEX".
using var conn = new SqliteConnection($"Data Source={path}");
conn.Open();
using var explain = conn.CreateCommand();
explain.CommandText = "EXPLAIN QUERY PLAN " + log.Commands.First();
try
{
    using var reader = explain.ExecuteReader();
    Console.WriteLine("\nQuery plan:");
    while (reader.Read()) Console.WriteLine("  " + reader.GetString(3));
}
catch (SqliteException e)
{
    Console.WriteLine($"\n(Could not explain the command automatically: {e.Message}. Run EXPLAIN QUERY PLAN yourself.)");
}
