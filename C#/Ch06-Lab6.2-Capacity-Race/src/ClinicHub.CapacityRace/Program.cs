// Lab 6.2, hands-on: two receptionists try to take the last place in a session at the same moment.
using ClinicHub.CapacityRace;

var store = new SessionStore(Path.Combine(Path.GetTempPath(), "capacity-race.db"));

await Race("Check, then act (pause 500 ms)", new CheckThenActBooker(store, TimeSpan.FromMilliseconds(500)));
await Race("Single conditional UPDATE", new ConditionalUpdateBooker(store));

async Task Race(string name, IBooker booker)
{
    store.Reset(sessionId: 1, capacity: 1);
    Console.WriteLine($"\n{name}: one place left, two receptionists click at once");
    try
    {
        var results = await Task.WhenAll(booker.TryTakePlaceAsync(1), booker.TryTakePlaceAsync(1));
        Console.WriteLine($"  receptionist A got a place: {results[0]}");
        Console.WriteLine($"  receptionist B got a place: {results[1]}");
        Console.WriteLine($"  places taken: {store.BookedIn(1)} of 1");
    }
    catch (NotImplementedException e)
    {
        Console.WriteLine($"  not written yet: {e.Message}");
    }
}
