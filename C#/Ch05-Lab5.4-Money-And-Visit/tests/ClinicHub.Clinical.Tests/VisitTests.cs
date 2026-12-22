namespace ClinicHub.Clinical.Tests;

/// <summary>Part C's invariants. These fail until the Visit aggregate is written.</summary>
public class VisitTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 22, 10, 0, 0, TimeSpan.FromHours(2));
    private static readonly ProcedureCode Physio = new("97110");
    private static readonly ProcedureCode Massage = new("97124");

    private static Visit NewVisit() => Visit.Open(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 12, 22));

    [Fact]
    public void Procedures_are_added_while_the_visit_is_open()
    {
        var visit = NewVisit();
        visit.AddProcedure(Physio);
        Assert.Equal([Physio], visit.Procedures);
    }

    [Fact]
    public void A_visit_without_procedures_cannot_be_completed() =>
        Assert.Throws<InvalidOperationException>(() => NewVisit().Complete(Now));

    [Fact]
    public void Completing_records_one_VisitCompleted_event()
    {
        var visit = NewVisit();
        visit.AddProcedure(Physio);
        visit.Complete(Now);

        Assert.Equal(VisitStatus.Completed, visit.Status);
        Assert.Single(visit.DomainEvents.OfType<VisitCompleted>(), e => e.VisitId == visit.Id);
    }

    [Fact]
    public void A_completed_visit_takes_no_new_procedures()
    {
        var visit = NewVisit();
        visit.AddProcedure(Physio);
        visit.Complete(Now);
        Assert.Throws<InvalidOperationException>(() => visit.AddProcedure(Massage));
    }

    [Fact]
    public void A_completed_visit_is_amended_only_with_a_reason_and_each_amendment_is_kept()
    {
        var visit = NewVisit();
        visit.AddProcedure(Physio);
        visit.Complete(Now);

        Assert.Throws<ArgumentException>(() => visit.Amend(Massage, "  ", Now));
        visit.Amend(Massage, "Doctor added massage after review", Now.AddHours(1));

        Assert.Equal([Physio, Massage], visit.Procedures);
        Assert.Single(visit.Amendments, a => a.Added == Massage && a.Reason.Contains("review"));
    }

    [Fact]
    public void Procedures_cannot_be_changed_from_outside()
    {
        var visit = NewVisit();
        visit.AddProcedure(Physio);
        Assert.False(visit.Procedures is ICollection<ProcedureCode> { IsReadOnly: false });
    }
}
