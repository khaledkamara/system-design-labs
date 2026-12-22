using ClinicHub.Scheduling.Api;
using Microsoft.AspNetCore.Authentication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<Store>();
builder.Services.AddControllers();
builder.Services.AddAuthentication(DemoTokenHandler.Scheme)
    .AddScheme<AuthenticationSchemeOptions, DemoTokenHandler>(DemoTokenHandler.Scheme, null);
builder.Services.AddAuthorization();   // step 3 is about this line

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program;
