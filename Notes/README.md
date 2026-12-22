# Notes for every language

## Code labs and paper labs

The workbook has six labs per chapter. Most are done on paper: you sort, decide, estimate and write decision
notes. These are the labs with code in this repository, in every language folder:

| Chapter | Lab | Folder | What you do in code |
|---|---|---|---|
| 1 | 1.1 Trace a request | `00-ClinicHub-Starter` | Book a visit and read where the time goes |
| 3 | 3.2 Ports for lab results | `Ch03-Lab3.2-Lab-Result-Ports` | Write two driven ports against the core's types |
| 3 | 3.3 Move one use case out of a controller | `Ch03-Lab3.3-Cancel-Use-Case` | Characterisation tests, a use case, a thin controller |
| 3 | 3.5 A Declared Page and its limits | `Ch03-Lab3.5-Declared-Page` | Declare the Rooms screen with Attritect |
| 4 | 4.4 Read the architecture test's report | `Ch04-Lab4.4-Architecture-Test` | Fix the violations, correct the test, add one |
| 5 | 5.4 Value objects and an aggregate | `Ch05-Lab5.4-Money-And-Visit` | Money and the Visit aggregate |
| 6 | 6.2 The right guard for each rule (hands-on) | `Ch06-Lab6.2-Capacity-Race` | Watch a race oversell, then guard it |
| 6 | 6.3 Make the slow page fast | `Ch06-Lab6.3-Slow-Patient-History` | Remove an N+1 and a non-sargable condition |
| 7 | 7.2 Design an idempotent operation | `Ch07-Lab7.2-Idempotent-Booking` | An idempotency key, and the retry loop bug |
| 7 | 7.4 A webhook handler that survives | `Ch07-Lab7.4-Webhook-Handler` | Signature, repeats, forward-only states |
| 9 | 9.5 Version changes and contract tests | `Ch09-Lab9.5-Version-Change` | A version change class (Part A) |
| 10 | 10.2 Outbox and inbox | `Ch10-Lab10.2-Outbox-And-Inbox` | Remove the dual write; handle repeats |
| 11 | 11.2 Build a read model | `Ch11-Lab11.2-Read-Model` | A projection that is safe to replay |
| 17 | 17.1 Find the broken access control | `Ch17-Lab17.1-Broken-Access-Control` | Close five open endpoints |

Every other lab, including the three projects and every "Your turn: TripNest" lab, is on paper. Two paper labs
have an optional hands-on part you can do with your own tools: 8.1 (count which folders change together in a real
repository's `git log --name-only`) and 10.1 (run a broker locally, kill a consumer before it acknowledges).

## Things that are the same in every lab

- **Tests are the goal.** A test that fails at the start says what the lab wants. Make it pass without changing
  what it checks. Where a README says a design choice is yours, change the test to match your choice and say why
  in your decision note.
- **SQLite stands in for SQL Server.** Every starter makes its own database file on first run, so there is nothing
  to install or reset. Delete the file to start again. The SQL Server scripts in [`sql`](sql/) are for the
  exercises the workbook describes on SQL Server itself.
- **Sign-in is a demo.** Starters read the clinic chain, the user and the role from request headers. That is
  never safe in a real system, and Lab 17.1 shows why.
- **Tenants are clinic chains.** Chain 1 is Nile Care and chain 2 is Rahma, as in the book. A user of one chain
  must never see the other's data.
- **Times are UTC in storage**, and shown in the clinic's own time zone (Africa/Cairo for the book's clinics).

## Attritect

ClinicHub's simple settings screens are Declared Pages (Book Chapter 3), run by
[Attritect](https://attritect.io), the author's open-source engine. It is used in the starter and in Lab 3.5, and
nowhere it would change what a lab teaches. Each language uses its own port: the NuGet packages for C#,
[Attritect.Python](https://github.com/khaledkamara/Attritect.Python) and
[Attritect.PHP](https://github.com/khaledkamara/Attritect.PHP).

## The decision journal

Every lab ends with a three-line decision note: the decision, why, and what it costs. Keep them in one file;
[`decision-journal-template.md`](decision-journal-template.md) is a start. In Project 1 you turn the best of them
into decision records.
