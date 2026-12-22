# Lab 5.4: Value objects and an aggregate (PHP)

Starter code for workbook Lab 5.4. The tests describe the rules; the code throws until you write it.

```bash
../vendor/bin/phpunit      # 10 tests fail at the start; make them pass
```

| Path | Part | Your work |
|---|---|---|
| `src/Money.php` | A | Write the value object (about 20 lines) |
| `src/Before/OldVisit.php` | B | Read it and list four or more problems (on paper) |
| `src/Visit.php` | C | Write the aggregate (40 to 60 lines) |
| `tests/MoneyTest.php`, `tests/VisitTest.php` | A, C | The rules, as tests |

The methods in `Visit.php` are a suggested shape. If your design differs, change the tests to match, but keep every
invariant tested. Lab 5.5 reuses `VisitCompleted`: leave its fields until then.
