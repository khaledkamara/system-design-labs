# Lab 4.4: Read the architecture test's report (Python)

Starter code for workbook Lab 4.4. ClinicHub's modules are cut down to the classes in the lab's report, and the
architecture test from Book Chapter 4 fails on them with that report, in Python's names
(`billing.internal.ClaimCalculator` for `Billing.Internal.ClaimCalculator`).

```bash
pytest                 # 1 test fails, printing the five-line report
```

| Path | What it is |
|---|---|
| `clinichub/<module>/` | One package per module, with `contracts` (others may use) and `internal` (others may not) |
| `tests/test_architecture.py` | The failing test. Add your step 4 test at the bottom. |
| `tests/modules.py` | The module list the test works from |
| `tests/dependencies.py` | A small dependency finder (a stand-in for import-linter or pytestarch) |

Make your verdicts on paper first (steps 1 and 3), then make them true in code. You are done when the report is
empty and your new test would fail if someone put a shared business helper back.
