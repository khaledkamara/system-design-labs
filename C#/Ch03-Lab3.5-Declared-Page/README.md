# Lab 3.5: A Declared Page and its limits (C#)

Starter code for workbook Lab 3.5, on [Attritect](https://attritect.io), the Declared Page engine the book uses
in Chapter 3. The book's insurance companies screen is already declared; you declare the Rooms screen.

```bash
dotnet test            # 3 insurance tests pass; 5 Rooms tests fail until you declare RoomModel
dotnet run --project src/ClinicHub.Settings
curl -H "X-Chain: 1" http://localhost:5000/api/crud/pages
```

| Path | What it is |
|---|---|
| `src/ClinicHub.Settings/Pages.cs` | The declared screens. Add `RoomModel` at the bottom (step 1). |
| `src/ClinicHub.Settings/Entities.cs` | The tables, including `Room` |
| `tests/.../InsuranceCompanyTests.cs` | What the engine does for the book's example: uniqueness per chain, over-posting, permissions |
| `tests/.../RoomsScreenTests.cs` | The Rooms screen as the lab describes it |

Demo sign-in: `X-Chain` picks the clinic chain, `X-Role` is `manager` (default) or `receptionist`.

Steps 2 and 3 are on paper. While you answer step 2, notice what you did not have to write in `RoomModel`, and
look for the test that proves each rule. Attritect's C# version checks `[Unique]` within the chain; if you need
"unique within the clinic", note how you would get it, which is part of the lab's question about limits.
