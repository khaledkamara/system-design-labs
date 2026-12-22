# Lab 11.2: Build a read model (Python)

Starter code for workbook Lab 11.2, steps 1 and 2: the integration events, an empty projection and tests for the
managers' "one row per clinic per day" dashboard. Steps 3 to 6 are on paper.

```bash
pytest                 # 4 tests fail until the read model is built
```

| Path | What it is |
|---|---|
| `reporting/events.py` | The five events, each with an id and its position in the log |
| `reporting/projection.py` | Yours: the table, the handlers, and the row the dashboard reads |
| `tests/test_projection.py` | Counts, a repeated cancellation, revenue, clinics and days kept apart |

A cancellation on the day of the visit and one a week before: which day's row should each change? Decide, write it
in your decision note, and add a test that says it.
