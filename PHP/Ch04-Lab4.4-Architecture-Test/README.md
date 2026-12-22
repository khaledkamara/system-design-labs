# Lab 4.4: Read the architecture test's report (PHP)

Starter code for workbook Lab 4.4. ClinicHub's modules are cut down to the classes in the lab's report, and the
architecture test from Book Chapter 4 fails on them with that report.

```bash
../vendor/bin/phpunit      # 1 test fails, printing the five-line report
```

| Path | What it is |
|---|---|
| `src/<Module>/` | One folder per module, with `Contracts` (others may use) and `Internal` (others may not) |
| `tests/ArchitectureTest.php` | The failing test. Add your step 4 test at the bottom. |
| `tests/Modules.php` | The module list the test works from |
| `tests/Dependencies.php` | A small dependency finder (a stand-in for Deptrac or PHPArkitect) |

Make your verdicts on paper first (steps 1 and 3), then make them true in code. You are done when the report is
empty and your new test would fail if someone put a shared business helper back.
