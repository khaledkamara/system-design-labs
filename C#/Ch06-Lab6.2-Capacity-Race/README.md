# Lab 6.2: The right guard for each rule, hands-on part (C#)

Starter code for the optional hands-on part of workbook Lab 6.2: see a check-then-act race sell the last place
twice, then stop it with one conditional statement. Parts A to C are on paper.

```bash
dotnet run --project src/ClinicHub.CapacityRace   # watch both receptionists get the last place
dotnet test                                       # 1 test passes (the race is real), 1 fails until you write the guard
```

| Path | What it is |
|---|---|
| `src/.../SessionStore.cs` | `CheckThenActBooker` (the race) and `ConditionalUpdateBooker` (yours to write) |
| `src/.../Program.cs` | Runs both against a session with one place left |
| `tests/.../RaceTests.cs` | Proves the race, and checks your guard under 20 parallel attempts |

This runs on SQLite so it needs nothing installed. To do the exercise as the workbook describes it, in two query
windows on SQL Server at READ COMMITTED, use `Notes/sql/lab-6.2-two-windows.sql` at the top of this repository.
