"""Lab 6.3: load the slow patient's history and show what the page costs.  python -m history [--reseed]"""

import sys
import tempfile
import time
from datetime import date
from pathlib import Path

from .db import SLOW_PATIENT, QueryLog, connect, create
from .page import PatientHistoryPage

path = str(Path(tempfile.gettempdir()) / "patient-history-python.db")
if not Path(path).exists() or "--reseed" in sys.argv:
    print("Creating the test database (about 40,000 visits)...")
    create(path, date.today())

log = QueryLog()
conn = connect(path, log)
start = time.perf_counter()
rows = PatientHistoryPage(conn).load(SLOW_PATIENT)
elapsed = (time.perf_counter() - start) * 1000
print(f"Rows: {len(rows)}   SQL statements sent: {len(log.statements)}   Time: {elapsed:.0f} ms")
print("\nFirst statement:\n" + log.statements[0])
print("\nQuery plan (look for SCAN, which reads every row, or USING INDEX):")
plain = connect(path)
for row in plain.execute("EXPLAIN QUERY PLAN " + log.statements[0]):
    print("  " + row[3])
