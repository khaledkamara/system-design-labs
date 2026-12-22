# Lab 6.3: Make the slow page fast (Python)

Starter code for workbook Lab 6.3. The "Patient history" page is here with the same two problems as the
workbook's C#: a non-sargable date condition, and lazy loading that sends two more queries per visit. The
`Visit` objects behave as an ORM's lazy-loaded objects would (SQLAlchemy's default, for example).

```bash
python -m history          # rows, SQL statements sent, time, the SQL and its query plan
pytest                     # 1 test passes, 2 fail until you rewrite the query
```

| Path | What it is |
|---|---|
| `history/page.py` | The page's query. Rewrite `load` (step 3). |
| `history/db.py` | The tables, the one index, the seed data and a `QueryLog` |
| `tests/test_patient_history.py` | Same rows as before; at most two statements; a sargable date condition |

For step 4, add your index in `db.create`, run `python -m history --reseed`, and compare the query plan before and
after. SQLite's plan says `SCAN` when it reads every row and `USING INDEX` or `USING COVERING INDEX` when it doesn't.
