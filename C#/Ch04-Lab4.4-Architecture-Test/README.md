# Lab 4.4: Read the architecture test's report (C#)

Starter code for workbook Lab 4.4. ClinicHub's modules are cut down to the classes in the lab's report, and the
architecture test from Book Chapter 4 fails on them with exactly that report.

```bash
dotnet test            # 1 test fails, printing the five-line report from the workbook
```

| Path | What it is |
|---|---|
| `src/ClinicHub.Modules/` | One folder per module, each with `Contracts` (others may use) and `Internal` (others may not) |
| `tests/.../ArchitectureTests.cs` | The failing test. Add your step 4 test at the bottom. |
| `tests/.../Modules.cs` | The module list the test works from |
| `tests/.../Dependencies.cs` | A small dependency finder (a stand-in for NetArchTest or ArchUnitNET) |

Make your verdicts on paper first (steps 1 and 3), then make them true in code: fix each real violation the way
you chose, correct the test where it reported something it should not, and add your new test. You are done when
the report is empty and your new test would fail if someone put a shared business helper back.
