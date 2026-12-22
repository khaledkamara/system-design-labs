namespace ClinicHub.CapacityRace.Tests;

public sealed class TempStore : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"race-{Guid.NewGuid():N}.db");
    public SessionStore Store { get; }
    public TempStore() => Store = new SessionStore(_path);
    public void Dispose()
    {
        foreach (var f in new[] { _path, _path + "-wal", _path + "-shm" })
            try { File.Delete(f); } catch (IOException) { }
    }
}

public class RaceTests : IClassFixture<TempStore>
{
    private readonly SessionStore _store;
    public RaceTests(TempStore temp) => _store = temp.Store;

    [Fact]
    public async Task Check_then_act_sells_the_last_place_twice()
    {
        _store.Reset(sessionId: 10, capacity: 1);
        var booker = new CheckThenActBooker(_store, TimeSpan.FromMilliseconds(300));

        var results = await Task.WhenAll(booker.TryTakePlaceAsync(10), booker.TryTakePlaceAsync(10));

        Assert.Equal([true, true], results);     // both receptionists were told yes...
        Assert.Equal(2, _store.BookedIn(10));    // ...and a session with one place now has two patients
    }

    [Fact]
    public async Task The_conditional_update_never_oversells()
    {
        _store.Reset(sessionId: 20, capacity: 3);
        var booker = new ConditionalUpdateBooker(_store);

        var results = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => Task.Run(() => booker.TryTakePlaceAsync(20))));

        Assert.Equal(3, results.Count(r => r));  // exactly three are told yes
        Assert.Equal(3, _store.BookedIn(20));    // and the table agrees
    }
}
