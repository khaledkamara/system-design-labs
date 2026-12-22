# ClinicHub starter (Python)

ClinicHub as Chapter 1 finds it: one application and one database, with the booking rules, the SQL and the call to
the SMS provider all inside one handler. Use it to explore the "before" picture, and for the hands-on part of
Lab 1.1. Standard library only, plus [Attritect for Python](https://github.com/khaledkamara/Attritect.Python) for
the settings screens.

```bash
pip install -r ../requirements.txt
python -m clinichub.app        # http://localhost:5080
pytest                         # 3 tests, all pass
```

```bash
# Book a visit and read the Server-Timing header: one entry per hop.
curl -i -X POST localhost:5080/api/bookings -H "Content-Type: application/json" -d '{"sessionId":3,"patientId":1}'
# A settings screen, as Nile Care and as Rahma.
curl -H "X-Chain: 1" localhost:5080/api/crud/insurance-companies
curl -H "X-Chain: 2" localhost:5080/api/crud/insurance-companies
```

The fake SMS provider is slow (300 to 1,200 ms) and fails about one call in ten. Book a few times and watch what
the patient gets when it fails, and what is left in the database.

| Path | What it is |
|---|---|
| `clinichub/bookings.py` | The old booking code: book, cancel, list |
| `clinichub/sms.py` | A stand-in for the outside SMS provider |
| `clinichub/settings.py` | Clinics, doctors and insurance companies as Declared Pages, run by Attritect |
| `clinichub/tracing.py` | Times each hop for the `Server-Timing` header |
| `clinichub/web.py` | Just enough web framework (standard library WSGI) |
| `clinichub/db.py` | Tables and seed data (Nile Care and Rahma) |

Sign-in is a demo: the `X-Chain` header picks the clinic chain. Never ship that.
