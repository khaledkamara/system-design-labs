// ClinicHub's public API for partner call centres (Lab 7.2, Part A).
using ClinicHub.PartnerApi;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton(new BookingStore(builder.Configuration.GetConnectionString("PartnerApi")!));
var app = builder.Build();
app.Services.GetRequiredService<BookingStore>().CreateTables();

// Not idempotent: every call makes a new booking, however many times the partner sends the same one.
// The partner's software sends an Idempotency-Key header with every booking; nothing reads it yet.
app.MapPost("/bookings", async (CreateBooking request, BookingStore store) =>
{
    var id = await store.InsertAsync(request);
    return Results.Created($"/bookings/{id}", new { id, request.PatientId, request.SlotId, status = "Booked" });
});

app.MapGet("/bookings", async (int patientId, BookingStore store) => Results.Ok(await store.ForPatientAsync(patientId)));

app.Run();

public partial class Program;
