namespace ClinicHub.Reporting;

// The integration events the managers' dashboard is built from (Lab 11.2). EventId is unique per event and stays
// the same if the log delivers it again. Offset is the event's position in its partition of the log.

public abstract record IntegrationEvent(Guid EventId, long Offset, int ClinicId);

public sealed record AppointmentBooked(Guid EventId, long Offset, int ClinicId, Guid AppointmentId, DateTimeOffset StartsAt)
    : IntegrationEvent(EventId, Offset, ClinicId);

public sealed record AppointmentCancelled(Guid EventId, long Offset, int ClinicId, Guid AppointmentId, DateTimeOffset StartsAt,
    DateTimeOffset CancelledAt) : IntegrationEvent(EventId, Offset, ClinicId);

public sealed record PatientCheckedIn(Guid EventId, long Offset, int ClinicId, Guid AppointmentId, DateTimeOffset At)
    : IntegrationEvent(EventId, Offset, ClinicId);

public sealed record ChargeCreated(Guid EventId, long Offset, int ClinicId, Guid ChargeId, decimal Amount, DateTimeOffset At)
    : IntegrationEvent(EventId, Offset, ClinicId);

public sealed record ChargeRefunded(Guid EventId, long Offset, int ClinicId, Guid ChargeId, decimal Amount, DateTimeOffset At)
    : IntegrationEvent(EventId, Offset, ClinicId);
