# Lab 7.2: Design an idempotent operation (PHP)

Starter code for workbook Lab 7.2. Part A's partner API makes a new booking on every call, and the tests play a
partner whose network drops replies. Part B's retry loop is the workbook's, in PHP.

```bash
../vendor/bin/phpunit      # 1 test passes, 4 fail until you build your design
# from the PHP folder:
php -S localhost:5083 Ch07-Lab7.2-Idempotent-Booking/public/index.php
```

| Path | Part | What it is |
|---|---|---|
| `src/App.php` | A | `POST /bookings`, not idempotent. The partner sends `Idempotency-Key`; nothing reads it yet. |
| `src/BookingStore.php` | A | The SQLite tables. Add what your key scheme stores. |
| `src/PaymentService.php` | B | The buggy retry loop |
| `tests/IdempotencyTest.php` | A | Retry after a lost reply, a repeat, a reused key with another booking |
| `tests/RetryLoopTest.php` | B | A charge that times out after it went through |

Write your answers to Part A on paper first, then build that design. The tests leave the status code for a reused
key to you; pick one and say why in your decision note.
