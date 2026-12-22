# Lab 6.2: The right guard for each rule, hands-on part (PHP)

Starter code for the optional hands-on part of workbook Lab 6.2: see a check-then-act race sell the last place
twice, then stop it with one conditional statement. Parts A to C are on paper. PHP has no threads, so each click
runs in its own PHP process, as two web requests would.

```bash
php bin/race.php           # watch both receptionists get the last place
../vendor/bin/phpunit      # 1 test passes (the race is real), 1 fails until you write the guard
```

| Path | What it is |
|---|---|
| `src/CheckThenActBooker.php` | The race |
| `src/ConditionalUpdateBooker.php` | Yours to write |
| `bin/take-place.php`, `src/Race.php` | One click per process, and a way to start several at once |
| `tests/RaceTest.php` | Proves the race, and checks your guard under 12 parallel clicks |

This runs on SQLite. To do the exercise as the workbook describes it, in two query windows on SQL Server at
READ COMMITTED, use `Notes/sql/lab-6.2-two-windows.sql` at the top of this repository.
