using Dapper;
using Microsoft.Data.Sqlite;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();

// A lab database: one table, created on start.
using (var conn = new SqliteConnection(app.Configuration["Db"]))
{
    conn.Execute("""
        CREATE TABLE IF NOT EXISTS Bookings (
            Id        INTEGER PRIMARY KEY AUTOINCREMENT,
            ChainId   INTEGER NOT NULL,
            PatientId INTEGER NOT NULL,
            StartUtc  TEXT    NOT NULL,
            Status    TEXT    NOT NULL)
        """);
}

app.MapControllers();
app.Run();

public partial class Program;
