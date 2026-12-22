# Lab 3.3: Move one use case out of a controller (Python)

Starter code for workbook Lab 3.3. The old cancel action is here in Python, on SQLite, with a fake SMS provider
for the tests. The workbook prints it in C#; the logic is the same line for line.

```bash
pytest                 # 2 tests pass at the start
```

| Path | What it is | Your work |
|---|---|---|
| `clinichub_cancel/old_controller.py` | The fat controller | Step 4: make the action thin |
| `clinichub_cancel/core/` | An empty core | Step 3: the use case and its driven ports |
| `tests/test_characterisation.py` | One example test; helpers in `conftest.py` | Step 1: three to five more |
| `tests/test_use_case.py` | Empty | Step 5: one unit test with fakes and a fake clock |
| `tests/test_core_boundary.py` | Checks the core imports no SQL, HTTP or web code | Keep it green |

Write the characterisation tests first and see them pass against the old code, then move the rules into the core,
then make the controller call it. You are done when every test passes, the core holds the rules, and the
controller action is under 10 lines.
