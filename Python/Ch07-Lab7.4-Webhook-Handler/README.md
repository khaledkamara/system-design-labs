# Lab 7.4: A webhook handler that survives (Python)

Starter code for workbook Lab 7.4, step 3: PayRiver's signing scheme, Payments' database and an empty
`WebhookHandler` for you to write. Steps 1, 2 and 4 are on paper; do step 2's walk-through before you code.

```bash
pytest                 # 5 tests fail until the handler is written
```

| Path | What it is |
|---|---|
| `payments/webhook.py` | Yours to write, following decision note 22 |
| `payments/db.py` | Payment attempts and the review list. Add the table your handler needs. |
| `payments/signature.py` | How PayRiver signs the body (HMAC-SHA256) |
| `tests/test_webhook_handler.py` | Signature, repeats, forward moves, backward moves |

Once the tests pass, feed your handler the lab's four events in their order of arrival, and check its answers
against your walk-through.
