# Lab 10.2: Outbox and inbox (PHP)

Starter code for workbook Lab 10.2: Ordering's `placeOrder` with the workbook's dual write, a broker you can
switch off, and the Loyalty service that consumes `OrderPlaced`.

```bash
../vendor/bin/phpunit      # 1 test passes, 5 fail until you build the outbox, the relay and the inbox
```

| Path | Part | What it is |
|---|---|---|
| `src/Ordering/OrderService.php` | A | `placeOrder` (the dual write) |
| `src/Ordering/OutboxRelay.php` | A | An empty relay |
| `src/Loyalty/OrderPlacedHandler.php` | B | An empty inbox handler; Loyalty's own database is next to it |
| `src/Messaging/` | | `Message` (its id stays the same on redelivery), `FakeBroker`, `OrderPlaced` |
| `tests/OutboxTest.php`, `tests/InboxTest.php` | A, B | A broker that is down, a relay run twice, a repeated message |

Each service has its own SQLite file, as each would have its own database. Part A's steps 3 and 4 and Part C are
on paper; once the tests pass, try a relay that crashes after publishing and before marking.
