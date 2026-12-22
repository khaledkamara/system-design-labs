namespace ClinicHub.Reporting.Tests;

/// <summary>These fail until the read model is built.</summary>
public sealed class ClinicDayProjectionTests : IDisposable
{
    private static readonly TimeSpan Cairo = TimeSpan.FromHours(2);
    private static readonly DateOnly Day = new(2026, 12, 23);
    private static readonly DateTimeOffset TenThirty = new(2026, 12, 23, 10, 30, 0, Cairo);

    private readonly string _path = Path.Combine(Path.GetTempPath(), $"reporting-{Guid.NewGuid():N}.db");
    private readonly ClinicDayProjection _projection;
    private long _offset;

    public ClinicDayProjectionTests()
    {
        _projection = new ClinicDayProjection(_path);
        _projection.CreateTables();
    }

    public void Dispose() { try { File.Delete(_path); } catch (IOException) { } }

    private long Next() => ++_offset;

    [Fact]
    public async Task A_booking_then_a_cancellation_counts_one_of_each()
    {
        var appointment = Guid.NewGuid();
        await _projection.HandleAsync(new AppointmentBooked(Guid.NewGuid(), Next(), 1, appointment, TenThirty));
        await _projection.HandleAsync(new AppointmentCancelled(Guid.NewGuid(), Next(), 1, appointment, TenThirty, TenThirty.AddHours(-5)));

        var row = await _projection.GetAsync(1, Day);
        Assert.Equal((1, 1), (row.Booked, row.Cancelled));
    }

    [Fact]
    public async Task A_cancellation_received_twice_counts_once()
    {
        var appointment = Guid.NewGuid();
        var cancelled = new AppointmentCancelled(Guid.NewGuid(), Next(), 1, appointment, TenThirty, TenThirty.AddHours(-5));
        await _projection.HandleAsync(new AppointmentBooked(Guid.NewGuid(), Next(), 1, appointment, TenThirty));
        await _projection.HandleAsync(cancelled);
        await _projection.HandleAsync(cancelled);

        Assert.Equal(1, (await _projection.GetAsync(1, Day)).Cancelled);
    }

    [Fact]
    public async Task Revenue_is_charges_minus_refunds()
    {
        await _projection.HandleAsync(new ChargeCreated(Guid.NewGuid(), Next(), 1, Guid.NewGuid(), 500m, TenThirty));
        var charge = Guid.NewGuid();
        await _projection.HandleAsync(new ChargeCreated(Guid.NewGuid(), Next(), 1, charge, 300m, TenThirty));
        await _projection.HandleAsync(new ChargeRefunded(Guid.NewGuid(), Next(), 1, charge, 300m, TenThirty.AddHours(1)));

        Assert.Equal(500m, (await _projection.GetAsync(1, Day)).Revenue);
    }

    [Fact]
    public async Task Clinics_and_days_are_kept_apart()
    {
        await _projection.HandleAsync(new AppointmentBooked(Guid.NewGuid(), Next(), 1, Guid.NewGuid(), TenThirty));
        await _projection.HandleAsync(new AppointmentBooked(Guid.NewGuid(), Next(), 2, Guid.NewGuid(), TenThirty));
        await _projection.HandleAsync(new AppointmentBooked(Guid.NewGuid(), Next(), 1, Guid.NewGuid(), TenThirty.AddDays(1)));

        Assert.Equal(1, (await _projection.GetAsync(1, Day)).Booked);
        Assert.Equal(1, (await _projection.GetAsync(2, Day)).Booked);
        Assert.Equal(0, (await _projection.GetAsync(3, Day)).Booked);
    }
}
