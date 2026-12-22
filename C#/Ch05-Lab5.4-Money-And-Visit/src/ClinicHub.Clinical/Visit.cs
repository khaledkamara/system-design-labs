namespace ClinicHub.Clinical;

public enum VisitStatus { Open, Completed }

public sealed record ProcedureCode(string Value);

public sealed record Amendment(string Reason, ProcedureCode Added, DateTimeOffset At);

/// <summary>Recorded when a visit is completed. Lab 5.5 Part B asks which fields it should carry.</summary>
public sealed record VisitCompleted(Guid VisitId);

/// <summary>
/// Part C. The Visit aggregate in the Clinical context. Its invariants:
/// procedures are added only while the visit is open; a visit is completed only if it has at least one procedure;
/// a completed visit is amended only with a reason, and every amendment is recorded; completing records VisitCompleted.
/// The members below are a suggested shape: change them if your design needs to, and update the tests to match.
/// Throw InvalidOperationException when a rule is broken and ArgumentException for a bad argument.
/// </summary>
public sealed class Visit
{
    public Guid Id { get; }
    public Guid AppointmentId { get; }
    public Guid PatientId { get; }
    public DateOnly ServiceDate { get; }
    public VisitStatus Status { get; }

    public IReadOnlyList<ProcedureCode> Procedures => throw new NotImplementedException("Lab 5.4 Part C");
    public IReadOnlyList<Amendment> Amendments => throw new NotImplementedException("Lab 5.4 Part C");
    public IReadOnlyList<object> DomainEvents => throw new NotImplementedException("Lab 5.4 Part C");

    private Visit(Guid id, Guid appointmentId, Guid patientId, DateOnly serviceDate)
    {
        Id = id; AppointmentId = appointmentId; PatientId = patientId; ServiceDate = serviceDate;
    }

    public static Visit Open(Guid id, Guid appointmentId, Guid patientId, DateOnly serviceDate) =>
        new(id, appointmentId, patientId, serviceDate);

    public void AddProcedure(ProcedureCode code) => throw new NotImplementedException("Lab 5.4 Part C");

    public void Complete(DateTimeOffset at) => throw new NotImplementedException("Lab 5.4 Part C");

    public void Amend(ProcedureCode added, string reason, DateTimeOffset at) => throw new NotImplementedException("Lab 5.4 Part C");
}
