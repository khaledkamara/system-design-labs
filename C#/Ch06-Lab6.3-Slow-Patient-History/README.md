# Lab 6.3: Make the slow page fast (C#)

Starter code for workbook Lab 6.3. The "Patient history" page is here as the workbook prints it, with lazy
loading on, against a SQLite test database of about 40,000 visits. Patient 7 is the slow case.

```bash
dotnet run --project src/ClinicHub.History   # rows, SQL commands sent, time, the SQL and its query plan
dotnet test                                  # 1 test passes, 2 fail until you rewrite the query
```

| Path | What it is |
|---|---|
| `src/.../PatientHistoryPage.cs` | The page's query. Rewrite `LoadAsync` (step 3). |
| `src/.../ClinicalDb.cs` | The model, its one index, and a `QueryLog` that records every SQL command |
| `src/.../SeedData.cs` | The test data (`--reseed` rebuilds it) |
| `tests/.../PatientHistoryTests.cs` | Same rows as before; at most two commands; a sargable date condition |

The number of commands you see may be lower than the workbook's worst case, because EF Core loads each
clinician once per context and patient 7 sees the same clinicians more than once. Work out the worst case anyway.

For step 4, add your index in `OnModelCreating`, run with `--reseed`, and compare the query plan before and after.
SQLite's plan says `SCAN` when it reads every row and `USING INDEX` or `USING COVERING INDEX` when it doesn't.
