using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicHub.Scheduling.Api.Controllers;

/// <summary>The six endpoints from workbook Lab 17.1, numbered as in the lab. Every one validates the token.</summary>
[ApiController]
public class SchedulingController(Store store) : ControllerBase
{
    // 1. Returns the appointments of a clinic.
    [Authorize]
    [HttpGet("appointments")]
    public IActionResult AppointmentsOfClinic(int clinicId) =>
        Ok(store.Appointments.Where(a => a.ClinicId == clinicId));

    // 2. Returns a patient's profile. Checks the role.
    [Authorize(Roles = "Receptionist,Doctor")]
    [HttpGet("patients/{id:int}")]
    public IActionResult Patient(int id) =>
        store.Patients.FirstOrDefault(p => p.Id == id) is { } p ? Ok(p) : NotFound();

    // 3. Returns a finished report file. Export ids are sequential.
    [Authorize]
    [HttpGet("exports/{exportId:int}/file")]
    public IActionResult ExportFile(int exportId) =>
        store.Exports.FirstOrDefault(e => e.Id == exportId) is { } e
            ? File(System.Text.Encoding.UTF8.GetBytes(e.Content), "text/csv", e.FileName)
            : NotFound();

    // 4. Cancels an appointment. The front end hides the button from users who may not cancel.
    [Authorize]
    [HttpPost("appointments/{id:int}/cancel")]
    public IActionResult Cancel(int id)
    {
        var appointment = store.Appointments.FirstOrDefault(a => a.Id == id);
        if (appointment == null) return NotFound();
        appointment.Status = "Cancelled";
        return Ok(new { appointment.Id, appointment.Status });
    }

    // 5. The developer forgot the authorisation attribute.
    [HttpGet("admin/settings")]
    public IActionResult AdminSettings() => Ok(store.AdminSettings);

    // 6. The signed-in patient's own appointments, using the user id in the token.
    [Authorize]
    [HttpGet("me/appointments")]
    public IActionResult MyAppointments()
    {
        var me = store.Patients.FirstOrDefault(p => p.UserId == User.UserId() && p.TenantId == User.TenantId());
        return me == null ? Ok(Array.Empty<Appointment>()) : Ok(store.Appointments.Where(a => a.PatientId == me.Id));
    }
}
