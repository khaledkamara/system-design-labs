// ClinicHub starter: the running project of the book "System Design", as Chapter 1 finds it.
using System.Security.Claims;
using ClinicHub.Api.Bookings;
using ClinicHub.Api.Data;
using ClinicHub.Api.Settings;
using ClinicHub.Api.Tracing;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ClinicHubDb>(o => o.UseSqlite(builder.Configuration.GetConnectionString("ClinicHub")));
builder.Services.AddControllers();
builder.Services.AddScoped<HopTimer>();
builder.Services.AddSingleton<SmsProvider>();

// The settings screens are Declared Pages (Book Chapter 3), run by Attritect. Tenants are clinic chains.
builder.Services
    .AddCrudEngine(o => o.AddPagesFrom(typeof(ClinicModel).Assembly).UseMultiTenancy<int>("ChainId"))
    .UseEntityFrameworkCore<ClinicHubDb>()
    .AddHttpApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClinicHubDb>();
    db.Database.EnsureCreated();          // a lab database: no migrations
    Seed.Run(db, DateTime.UtcNow);
}

// DEMO SIGN-IN ONLY. The caller picks a clinic chain with the X-Chain header (1 = Nile Care, 2 = Rahma) and is
// allowed every settings page. A real ClinicHub uses real sign-in; never ship this.
app.Use((context, next) =>
{
    var chain = context.Request.Headers["X-Chain"].FirstOrDefault() ?? "1";
    context.User = new ClaimsPrincipal(new ClaimsIdentity(
    [
        new Claim(ClaimTypes.Name, "demo"),
        new Claim("tenant_id", chain),
        new Claim("permission", "crud:*"),
    ], "Demo"));
    return next(context);
});

app.UseHopTimer();
app.MapControllers();
app.MapCrudEngine();      // /api/crud/clinics, /api/crud/doctors, /api/crud/insurance-companies, /api/crud/pages
app.MapGet("/", () => Results.Text(
    "ClinicHub starter. Try POST /api/bookings {\"sessionId\":3,\"patientId\":1} or GET /api/crud/doctors."));

app.Run();

/// <summary>Exposed for the tests.</summary>
public partial class Program;
