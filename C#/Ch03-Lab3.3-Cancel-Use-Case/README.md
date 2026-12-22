# Lab 3.3: Move one use case out of a controller (C#)

Starter code for workbook Lab 3.3. The old `Cancel` action is here as the workbook prints it, running on SQLite,
with a fake SMS provider for the tests.

```bash
dotnet test            # 2 tests pass at the start
```

| Path | What it is | Your work |
|---|---|---|
| `src/ClinicHub.Cancel.Api/Controllers/OldBookingsController.cs` | The fat controller | Step 4: make the action thin |
| `src/ClinicHub.Cancel.Core/` | An empty core | Step 3: the use case and its driven ports |
| `tests/.../CharacterisationTests.cs` | One example test and helpers | Step 1: three to five more |
| `tests/.../UseCaseTests.cs` | Empty | Step 5: one unit test with fakes and a fake clock |
| `tests/.../CoreBoundaryTests.cs` | Checks the core uses no SQL, HttpClient or ASP.NET Core | Keep it green |

Work in this order: write the characterisation tests and see them pass against the old code, then move the rules
into the core, then make the controller call it. The characterisation tests must still pass at the end.

You are done when every test passes, the core holds the rules, and the controller action is under 10 lines.
