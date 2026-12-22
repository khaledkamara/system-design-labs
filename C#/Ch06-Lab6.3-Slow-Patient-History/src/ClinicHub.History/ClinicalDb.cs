using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace ClinicHub.History;

public class Clinician
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
}

public class Visit
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public int ClinicianId { get; set; }
    public DateTime ServiceDate { get; set; }
    public string Notes { get; set; } = "";                 // wide column the page never shows
    public virtual Clinician Clinician { get; set; } = null!;
    public virtual ICollection<Procedure> Procedures { get; set; } = [];
}

public class Procedure
{
    public int Id { get; set; }
    public int VisitId { get; set; }
    public string Code { get; set; } = "";
}

public class ClinicalDb(DbContextOptions<ClinicalDb> options) : DbContext(options)
{
    public DbSet<Clinician> Clinicians => Set<Clinician>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<Procedure> Procedures => Set<Procedure>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        // As the workbook describes it: the only index on Visits is on PatientId.
        model.Entity<Visit>().HasIndex(v => v.PatientId);
    }

    /// <summary>A context on a SQLite file, with lazy loading on (as in the lab) and every SQL command recorded.</summary>
    public static ClinicalDb Open(string path, QueryLog log) => new(new DbContextOptionsBuilder<ClinicalDb>()
        .UseSqlite($"Data Source={path};Pooling=False")
        .UseLazyLoadingProxies()
        .AddInterceptors(log)
        .Options);
}

/// <summary>Counts the SQL commands a piece of code sends, and keeps their text with the parameter values filled in.</summary>
public sealed class QueryLog : DbCommandInterceptor
{
    public List<string> Commands { get; } = [];
    public void Clear() => Commands.Clear();

    private static string Inline(DbCommand command)
    {
        var sql = command.CommandText;
        foreach (var p in command.Parameters.Cast<DbParameter>().OrderByDescending(p => p.ParameterName.Length))
            sql = sql.Replace(p.ParameterName, p.Value switch
            {
                null or DBNull => "NULL",
                string s => $"'{s.Replace("'", "''")}'",
                DateTime d => $"'{d:yyyy-MM-dd HH:mm:ss}'",
                bool b => b ? "1" : "0",
                var v => Convert.ToString(v, System.Globalization.CultureInfo.InvariantCulture) ?? "NULL",
            });
        return sql;
    }

    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData,
        InterceptionResult<DbDataReader> result)
    {
        Commands.Add(Inline(command));
        return result;
    }

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
        CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        Commands.Add(Inline(command));
        return ValueTask.FromResult(result);
    }
}
