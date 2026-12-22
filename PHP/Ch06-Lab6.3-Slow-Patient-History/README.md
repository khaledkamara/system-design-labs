# Lab 6.3: Make the slow page fast (PHP)

Starter code for workbook Lab 6.3. The "Patient history" page is here with the same two problems as the
workbook's C#: a non-sargable date condition, and lazy loading that sends two more queries per visit. The `Visit`
objects behave as an ORM's lazy-loaded objects would (Doctrine's default, for example).

```bash
php bin/history.php        # rows, SQL statements sent, time, the SQL and its query plan
../vendor/bin/phpunit      # 1 test passes, 2 fail until you rewrite the query
```

| Path | What it is |
|---|---|
| `src/PatientHistoryPage.php` | The page's query. Rewrite `load` (step 3). |
| `src/Visit.php` | The lazy-loading visit |
| `src/Db.php`, `src/SeedData.php` | A connection that records every statement, and the test data |
| `tests/PatientHistoryTest.php` | Same rows as before; at most two statements; a sargable date condition |

For step 4, add your index in `SeedData::create`, run `php bin/history.php --reseed`, and compare the query plan
before and after. SQLite's plan says `SCAN` when it reads every row and `USING INDEX` when it doesn't.
