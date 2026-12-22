# Lab 10.2: Outbox and inbox (Python)

Starter code for workbook Lab 10.2: Ordering's `place_order` with the workbook's dual write, a broker you can
switch off, and the Loyalty service that consumes `OrderPlaced`.

```bash
pytest                 # 1 test passes, 5 fail until you build the outbox, the relay and the inbox
```

| Path | Part | What it is |
|---|---|---|
| `ordering/service.py` | A | `OrderService.place_order` (the dual write) and an empty `OutboxRelay` |
| `loyalty/handler.py` | B | An empty `OrderPlacedHandler` and Loyalty's own database |
| `messaging/bus.py` | | `Message` (its `id` stays the same on redelivery), `FakeBroker`, `OrderPlaced` |
| `tests/test_outbox.py`, `tests/test_inbox.py` | A, B | A broker that is down, a relay run twice, a repeated message |

Each service has its own SQLite file, as each would have its own database. Part A's steps 3 and 4 and Part C are
on paper; once the tests pass, try a relay that crashes after publishing and before marking.
