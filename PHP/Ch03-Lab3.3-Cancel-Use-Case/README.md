# Lab 3.3: Move one use case out of a controller (PHP)

Starter code for workbook Lab 3.3. The old cancel action is here in PHP, on SQLite, with a fake SMS provider for
the tests. The workbook prints it in C#; the logic is the same line for line.

```bash
../vendor/bin/phpunit      # 2 tests pass; 1 is marked incomplete until you write step 5
```

| Path | What it is | Your work |
|---|---|---|
| `src/OldBookingsController.php` | The fat controller | Step 4: make the action thin |
| `src/Core/` | An empty core | Step 3: the use case and its driven ports |
| `tests/CharacterisationTest.php` | One example test; helpers in `OldControllerTestCase.php` | Step 1: three to five more |
| `tests/UseCaseTest.php` | Marked incomplete | Step 5: one unit test with fakes and a fake clock |
| `tests/CoreBoundaryTest.php` | Checks the core uses no PDO, HTTP calls or web classes | Keep it green |

Write the characterisation tests first and see them pass against the old code, then move the rules into the core,
then make the controller call it. You are done when every test passes, the core holds the rules, and the
controller action is under 10 lines.
