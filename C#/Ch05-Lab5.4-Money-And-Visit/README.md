# Lab 5.4: Value objects and an aggregate (C#)

Starter code for workbook Lab 5.4. The tests describe the rules; the code throws `NotImplementedException`
until you write it.

```bash
dotnet test            # 10 tests fail at the start; make them pass
```

| Path | Part | Your work |
|---|---|---|
| `src/ClinicHub.Clinical/Money.cs` | A | Write the value object (about 20 lines) |
| `src/ClinicHub.Clinical/Before/OldVisit.cs` | B | Read it and list four or more problems (on paper) |
| `src/ClinicHub.Clinical/Visit.cs` | C | Write the aggregate (40 to 60 lines) |
| `tests/.../MoneyTests.cs`, `VisitTests.cs` | A, C | The rules, as tests |

The members in `Visit.cs` are a suggested shape. If your design differs (a different way to amend, say), change
the tests to match, but keep every invariant tested. Lab 5.5 reuses `VisitCompleted`: leave its fields until then.
