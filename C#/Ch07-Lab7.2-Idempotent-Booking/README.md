# Lab 7.2: Design an idempotent operation (C#)

Starter code for workbook Lab 7.2. Part A's partner API makes a new booking on every call, and the tests play a
partner whose network drops replies. Part B's retry loop is the one the workbook prints.

```bash
dotnet test            # 1 test passes, 4 fail until you build your design
dotnet run --project src/ClinicHub.PartnerApi
```

| Path | Part | What it is |
|---|---|---|
| `src/.../Program.cs` | A | `POST /bookings`, not idempotent. The partner sends `Idempotency-Key`; nothing reads it yet. |
| `src/.../BookingStore.cs` | A | The SQLite tables. Add what your key scheme stores. |
| `src/.../PayRiver.cs` | B | `PaymentService` with the buggy retry loop |
| `tests/.../IdempotencyTests.cs` | A | Retry after a lost reply, a repeat, a reused key with another booking |
| `tests/.../RetryLoopTests.cs` | B | A charge that times out after it went through |

Write your answers to Part A on paper first (who makes the key, what is stored, for how long, what a repeat gets),
then build that design. The tests leave the status code for a reused key to you; pick one and say why in your
decision note. Two partners sending the same key at the same moment is worth a test of your own.
