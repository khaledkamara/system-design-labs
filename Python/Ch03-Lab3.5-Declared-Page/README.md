# Lab 3.5: A Declared Page and its limits (Python)

Starter code for workbook Lab 3.5, on [Attritect for Python](https://github.com/khaledkamara/Attritect.Python).
The book's insurance companies screen is already declared; you declare the Rooms screen.

```bash
pytest                 # 3 insurance tests pass; 5 Rooms tests fail until you declare RoomModel
python -m clinichub_settings.app
curl -H "X-Chain: 1" localhost:5082/api/crud/pages
```

| Path | What it is |
|---|---|
| `clinichub_settings/pages.py` | The declared screens. Add `RoomModel` and put it in `PAGES` (step 1). |
| `clinichub_settings/app.py` | The engine, the demo sign-in and seed clinics |
| `tests/test_insurance_companies.py` | What the engine does for the book's example |
| `tests/test_rooms_screen.py` | The Rooms screen as the lab describes it |

Demo sign-in: `X-Chain` picks the clinic chain, `X-Role` is `manager` (default) or `receptionist`. The Python port
has no separate entity class here: the engine makes the table from the page itself.

Steps 2 and 3 are on paper. While you answer step 2, notice what you did not have to write in `RoomModel`, and find
the test that proves each rule. The Python port can say "unique within the clinic" (`Unique(within=...)`); the C#
version can't yet, which is worth a line in your answer about the engine's limits.
