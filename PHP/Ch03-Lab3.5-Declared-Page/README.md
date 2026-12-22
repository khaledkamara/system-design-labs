# Lab 3.5: A Declared Page and its limits (PHP)

Starter code for workbook Lab 3.5, on [Attritect for PHP](https://github.com/khaledkamara/Attritect.PHP). The
book's insurance companies screen is already declared; you declare the Rooms screen.

```bash
../vendor/bin/phpunit      # 3 insurance tests pass; 5 Rooms tests fail until you declare RoomModel
# from the PHP folder:
php -S localhost:5082 Ch03-Lab3.5-Declared-Page/public/index.php
curl -H "X-Chain: 1" localhost:5082/api/crud/pages
```

| Path | What it is |
|---|---|
| `src/RoomModel.php` | Yours to create (step 1); then add it to `src/Pages.php` |
| `src/InsuranceCompanyModel.php`, `src/ClinicModel.php` | Declared screens, the first one from the book |
| `src/App.php` | The engine, the demo sign-in and seed clinics |
| `tests/InsuranceCompanyTest.php` | What the engine does for the book's example |
| `tests/RoomsScreenTest.php` | The Rooms screen as the lab describes it |

Demo sign-in: `X-Chain` picks the clinic chain, `X-Role` is `manager` (default) or `receptionist`.

Steps 2 and 3 are on paper. While you answer step 2, notice what you did not have to write in `RoomModel`, and find
the test that proves each rule. The PHP port can say "unique within the clinic" (`Unique(within: ...)`); the C#
version can't yet, which is worth a line in your answer about the engine's limits.
