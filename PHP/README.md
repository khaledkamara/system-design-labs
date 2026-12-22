# PHP labs

The same labs as the C# folder, in PHP. The workbook prints its code in C#; each lab here does the same thing line
for line, so the workbook's steps work as written.

## What you need

- PHP 8.2 or later with `pdo_sqlite` and `mbstring`, and [Composer](https://getcomposer.org).
- `composer install`, once, in this folder: PHPUnit, and Attritect for PHP (from GitHub) for the starter and
  Lab 3.5. Everything else is plain PHP: SQLite through PDO, and a tiny web layer in the labs that need one.

```bash
composer install
cd Ch03-Lab3.3-Cancel-Use-Case
../vendor/bin/phpunit
```

Run PHPUnit inside one lab's folder: each folder has its own `phpunit.xml`, and all share this folder's `vendor`.
Labs with a server run with PHP's built-in one, from this folder, for example
`php -S localhost:5080 00-ClinicHub-Starter/public/index.php`.

## The labs

| Folder | Workbook lab | At the start |
|---|---|---|
| `00-ClinicHub-Starter` | Lab 1.1 hands-on, and a sandbox for Part I | 3 tests pass |
| `Ch03-Lab3.2-Lab-Result-Ports` | 3.2 Ports for lab results | 1 test passes |
| `Ch03-Lab3.3-Cancel-Use-Case` | 3.3 Move one use case out of a controller | 2 pass; you write the rest |
| `Ch03-Lab3.5-Declared-Page` | 3.5 A Declared Page and its limits (uses Attritect) | 3 pass, 5 fail |
| `Ch04-Lab4.4-Architecture-Test` | 4.4 Read the architecture test's report | 1 fails with the lab's report |
| `Ch05-Lab5.4-Money-And-Visit` | 5.4 Value objects and an aggregate | 10 fail |
| `Ch06-Lab6.2-Capacity-Race` | 6.2 hands-on: the check-then-act race | 1 passes, 1 fails |
| `Ch06-Lab6.3-Slow-Patient-History` | 6.3 Make the slow page fast | 1 passes, 2 fail |
| `Ch07-Lab7.2-Idempotent-Booking` | 7.2 Design an idempotent operation | 1 passes, 4 fail |
| `Ch07-Lab7.4-Webhook-Handler` | 7.4 A webhook handler that survives | 5 fail |
| `Ch09-Lab9.5-Version-Change` | 9.5 Version changes (Part A) | 1 passes, 3 fail |
| `Ch10-Lab10.2-Outbox-And-Inbox` | 10.2 Outbox and inbox | 1 passes, 5 fail |
| `Ch11-Lab11.2-Read-Model` | 11.2 Build a read model | 4 fail |
| `Ch17-Lab17.1-Broken-Access-Control` | 17.1 Find the broken access control | 1 passes, 5 fail |

A failing test is the lab's goal written down: make it pass without changing what it checks. Each folder's README
says which files are yours to change.
