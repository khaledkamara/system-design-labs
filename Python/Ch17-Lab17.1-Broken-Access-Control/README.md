# Lab 17.1: Find the broken access control (Python)

Starter code for workbook Lab 17.1: the clinic scheduling API with the lab's six endpoints, and tests that try
what an attacker would.

```bash
pytest                 # 5 tests fail (one per open endpoint); the endpoint 6 test passes
```

| Path | What it is |
|---|---|
| `scheduling_api/app.py` | The six endpoints, numbered as in the lab, and the router's set-up (step 3) |
| `scheduling_api/web.py` | A tiny framework with sign-in and roles; `Authorization: Demo <user>;<tenant>;<role>` |
| `scheduling_api/data.py` | Two tenants (1 Nile Care, 2 Rahma) in memory |
| `tests/test_attacks.py` | One attack per endpoint |

Do steps 1 and 2 on paper first, then fix the code: each check where you said it belongs, and the one setting from
step 3. Keep the endpoint 6 test passing. When all pass, add a test that signs in as tenant B and tries every
endpoint with tenant A's ids.
