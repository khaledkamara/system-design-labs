# Lab 7.2: Design an idempotent operation (Python)

Starter code for workbook Lab 7.2. Part A's partner API makes a new booking on every call, and the tests play a
partner whose network drops replies. Part B's retry loop is the workbook's, in Python.

```bash
pytest                       # 1 test passes, 4 fail until you build your design
python -m partner_api.app    # http://localhost:5083
```

| Path | Part | What it is |
|---|---|---|
| `partner_api/app.py` | A | `POST /bookings`, not idempotent. The partner sends `Idempotency-Key`; nothing reads it yet. |
| `partner_api/store.py` | A | The SQLite tables. Add what your key scheme stores. |
| `partner_api/payriver.py` | B | `PaymentService` with the buggy retry loop |
| `tests/test_idempotency.py` | A | Retry after a lost reply, a repeat, a reused key with another booking |
| `tests/test_retry_loop.py` | B | A charge that times out after it went through |

Write your answers to Part A on paper first, then build that design. The tests leave the status code for a reused
key to you; pick one and say why in your decision note.
