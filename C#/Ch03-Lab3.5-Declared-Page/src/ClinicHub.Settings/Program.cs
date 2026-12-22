using System.Security.Claims;
using ClinicHub.Settings;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<SettingsDb>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Settings")));
builder.Services
    .AddCrudEngine(o => o.AddPagesFrom(typeof(ClinicModel).Assembly).UseMultiTenancy<int>("ChainId"))
    .UseEntityFrameworkCore<SettingsDb>()
    .AddHttpApi();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SettingsDb>();
    db.Database.EnsureCreated();
    if (!db.Clinics.Any())
    {
        db.Clinics.AddRange(
            new Clinic { Id = 1, ChainId = 1, Name = "Nile Care Smouha" },
            new Clinic { Id = 2, ChainId = 1, Name = "Nile Care Dokki" },
            new Clinic { Id = 3, ChainId = 2, Name = "Rahma Heliopolis" });
        db.SaveChanges();
    }
}

// DEMO SIGN-IN ONLY. X-Chain picks the clinic chain (1 = Nile Care, 2 = Rahma).
// X-Role: "manager" (default) may do everything; "receptionist" may only view settings.
app.Use((context, next) =>
{
    var chain = context.Request.Headers["X-Chain"].FirstOrDefault() ?? "1";
    var role = context.Request.Headers["X-Role"].FirstOrDefault() ?? "manager";
    var claims = new List<Claim> { new(ClaimTypes.Name, $"demo-{role}"), new("tenant_id", chain) };
    if (role == "manager") claims.Add(new Claim("permission", "crud:*"));
    else claims.AddRange(new[] { "clinics", "insurance", "rooms" }.Select(p => new Claim("permission", $"crud:{p}:view")));
    context.User = new ClaimsPrincipal(new ClaimsIdentity(claims, "Demo"));
    return next(context);
});

app.MapCrudEngine();   // GET /api/crud/pages lists every declared screen
app.Run();

public partial class Program;
