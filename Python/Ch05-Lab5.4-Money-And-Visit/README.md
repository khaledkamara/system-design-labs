# Lab 5.4: Value objects and an aggregate (Python)

Starter code for workbook Lab 5.4. The tests describe the rules; the code raises `NotImplementedError` until you
write it.

```bash
pytest                 # 10 tests fail at the start; make them pass
```

| Path | Part | Your work |
|---|---|---|
| `clinical/money.py` | A | Write the value object (about 20 lines) |
| `clinical/before/old_visit.py` | B | Read it and list four or more problems (on paper) |
| `clinical/visit.py` | C | Write the aggregate (40 to 60 lines) |
| `tests/test_money.py`, `tests/test_visit.py` | A, C | The rules, as tests |

The methods in `visit.py` are a suggested shape. If your design differs, change the tests to match, but keep every
invariant tested. Lab 5.5 reuses `VisitCompleted`: leave its fields until then.
