# Lab 10.2: Outbox and inbox (C#)

Starter code for workbook Lab 10.2: Ordering's `PlaceOrder` as the workbook prints it, a broker you can switch
off, and the Loyalty service that consumes `OrderPlaced`.

```bash
dotnet test            # 1 test passes, 5 fail until you build the outbox, the relay and the inbox
```

| Path | Part | What it is |
|---|---|---|
| `src/ClinicHub.Ordering/Ordering.cs` | A | `OrderService.PlaceOrder` (the dual write) and an empty `OutboxRelay` |
| `src/ClinicHub.Loyalty/Loyalty.cs` | B | An empty `OrderPlacedHandler` and Loyalty's own database |
| `src/ClinicHub.Messaging/Bus.cs` | | `Message` (its `Id` stays the same on redelivery), `FakeBroker`, `OrderPlaced` |
| `tests/.../OutboxTests.cs`, `InboxTests.cs` | A, B | A broker that is down, a relay run twice, a repeated message |

Each service has its own SQLite file, as each service would have its own database. Part A's steps 3 and 4 and
Part C are on paper; once the tests pass, try a relay that crashes after publishing and before marking, and see
which side has to cope.
