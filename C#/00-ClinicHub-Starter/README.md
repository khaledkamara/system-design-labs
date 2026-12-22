# ClinicHub starter (C#)

ClinicHub is the running project of the book. This is ClinicHub as Chapter 1 finds it: one ASP.NET Core
application and one database, with the booking rules, the SQL and the call to the SMS provider all inside one
controller. Use it to explore the "before" picture, and for the hands-on part of Lab 1.1.

## Run it

```bash
dotnet run --project src/ClinicHub.Api          # http://localhost:5080
dotnet test                                     # 3 tests, all pass
```

The database is a SQLite file (`clinichub.db`), created and seeded on first run. Delete it to start again.
The book's examples use SQL Server; nothing here depends on SQLite except the connection string.

## Try it

```bash
# Book a visit (session 3, patient 1) and look at the Server-Timing header: one entry per hop.
curl -i -X POST http://localhost:5080/api/bookings -H "Content-Type: application/json" \
     -d '{"sessionId":3,"patientId":1}'

# A settings screen, as Nile Care (X-Chain: 1) and as Rahma (X-Chain: 2).
curl -H "X-Chain: 1" http://localhost:5080/api/crud/insurance-companies
curl -H "X-Chain: 2" http://localhost:5080/api/crud/insurance-companies
```

The fake SMS provider is slow (300 to 1,200 ms) and fails about one call in ten, like a real one on a bad day.
Book a few times and watch what the patient gets when it fails, and what is left in the database.

## What is inside

| Path | What it is |
|---|---|
| `Bookings/BookingsController.cs` | The old booking code: book, cancel, list. Rules, SQL and SMS in one place. |
| `Bookings/SmsProvider.cs` | A stand-in for the outside SMS provider. Settings under `Sms` in `appsettings.json`. |
| `Settings/SettingsPages.cs` | Clinics, doctors and insurance companies as Declared Pages, run by [Attritect](https://attritect.io). |
| `Tracing/HopTimer.cs` | Times each hop and writes the `Server-Timing` header and a log line. |
| `Data/` | The entities, the EF Core context and the seed data (Nile Care and Rahma). |

Sign-in is a demo: the `X-Chain` header picks the clinic chain. Never ship that.
