# Lab 9.5: Version changes and contract tests (PHP)

Starter code for workbook Lab 9.5, Part A: a small version pipeline (the API builds today's response, then
undoes each newer change for a pinned partner) and an empty version change for you to write. Parts B and C are on
paper.

```bash
../vendor/bin/phpunit      # 1 test passes, 3 fail until StartsAtInUtc is written
```

| Path | What it is |
|---|---|
| `src/StartsAtInUtc.php` | Your version change |
| `src/VersionChange.php`, `src/VersionPipeline.php` | The interface and the pipeline that applies it |
| `tests/StartsAtInUtcTest.php` | Cairo and Riyadh clinics, other fields, a current partner |

Decide for yourself whether the old shape keeps `clinicTimeZone`, and add a test that says what you chose. A
Cairo appointment in July is worth a test too: Egypt changes its clocks in summer.
