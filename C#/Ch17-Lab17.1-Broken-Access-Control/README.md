# Lab 17.1: Find the broken access control (C#)

Starter code for workbook Lab 17.1: the clinic scheduling API with the lab's six endpoints, and tests that try
what an attacker would.

```bash
dotnet test            # 5 tests fail (one per open endpoint); the endpoint 6 test passes
```

| Path | What it is |
|---|---|
| `src/.../Controllers/SchedulingController.cs` | The six endpoints, numbered as in the lab |
| `src/.../Program.cs` | Authentication and authorisation set-up (step 3 is about this) |
| `src/.../DemoTokens.cs` | A stand-in for real token validation: `Authorization: Demo <user>;<tenant>;<role>` |
| `src/.../Data.cs` | Two tenants (1 Nile Care, 2 Rahma) in memory |
| `tests/.../AttackTests.cs` | One attack per endpoint |

Do steps 1 and 2 on paper first, then fix the code: each check where you said it belongs, and the one setting from
step 3. Keep the endpoint 6 test passing. When all pass, add the test the workbook's Chapter 17 recommends: sign in
as tenant B and try every endpoint with tenant A's ids.
