# Lab 9.5: Version changes and contract tests (Python)

Starter code for workbook Lab 9.5, Part A: a small version pipeline (the API builds today's response, then
undoes each newer change for a pinned partner) and an empty version change for you to write. Parts B and C are on
paper.

```bash
pytest                 # 1 test passes, 3 fail until StartsAtInUtc is written
```

| Path | What it is |
|---|---|
| `partner_contracts/starts_at_in_utc.py` | Your version change |
| `partner_contracts/versioning.py` | The `VersionChange` protocol and the pipeline that applies it |
| `tests/test_starts_at_in_utc.py` | Cairo and Riyadh clinics, other fields, a current partner |

Decide for yourself whether the old shape keeps `clinicTimeZone`, and add a test that says what you chose. A
Cairo appointment in July is worth a test too: Egypt changes its clocks in summer.
