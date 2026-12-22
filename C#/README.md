# C# labs

The book's main stack: C# on .NET 10 with ASP.NET Core. Each folder is one lab (or the ClinicHub starter) with its
own small solution, so you can open and run it alone.

## What you need

- The [.NET 10 SDK](https://dotnet.microsoft.com/download).
- Nothing else. The labs use SQLite files, created on first run; the book's SQL Server is optional.

```bash
cd "Ch03-Lab3.3-Cancel-Use-Case"
dotnet test
```

`SystemDesignLabs.slnx` opens every lab at once in Visual Studio or Rider, and `dotnet build SystemDesignLabs.slnx`
builds them all. Don't run `dotnet test` on it and expect green: most labs start with failing tests on purpose.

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

[Attritect](https://attritect.io) runs ClinicHub's simple settings screens in the starter and in Lab 3.5, as the
book does in Chapter 3. It comes from NuGet; nothing to install by hand.
