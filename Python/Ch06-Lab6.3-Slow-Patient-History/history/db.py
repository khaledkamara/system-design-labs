"""The Clinical database for Lab 6.3, with a query log, and the lazy-loading objects an ORM would give you."""

from __future__ import annotations

import random
import sqlite3
from datetime import date, timedelta
from pathlib import Path

SLOW_PATIENT = 7


class QueryLog:
    """Records every SQL statement a connection runs (sqlite3's trace callback)."""

    def __init__(self) -> None:
        self.statements: list[str] = []

    def __call__(self, sql: str) -> None:
        if sql.lstrip().upper().startswith("SELECT"):
            self.statements.append(sql)


def connect(path: str, log: QueryLog | None = None) -> sqlite3.Connection:
    conn = sqlite3.connect(path)
    conn.row_factory = sqlite3.Row
    if log is not None:
        conn.set_trace_callback(log)
    return conn


def create(path: str, today: date) -> None:
    """40 clinicians, 400 patients, about 40,000 visits. Patient 7 has 120 visits in the last two years, and 30 much
    older ones. The real table has 14 million rows; the shape is what matters. As in the lab, the only index on
    Visits is on PatientId."""
    Path(path).unlink(missing_ok=True)
    rnd = random.Random(42)
    conn = sqlite3.connect(path)
    conn.executescript("""
        CREATE TABLE Clinicians (Id INTEGER PRIMARY KEY, FullName TEXT NOT NULL);
        CREATE TABLE Visits (Id INTEGER PRIMARY KEY, PatientId INTEGER NOT NULL, ClinicianId INTEGER NOT NULL,
                             ServiceDate TEXT NOT NULL, Notes TEXT NOT NULL);
        CREATE INDEX IX_Visits_PatientId ON Visits (PatientId);
        CREATE TABLE Procedures (Id INTEGER PRIMARY KEY, VisitId INTEGER NOT NULL, Code TEXT NOT NULL);
        CREATE INDEX IX_Procedures_VisitId ON Procedures (VisitId);
    """)
    conn.executemany("INSERT INTO Clinicians VALUES (?, ?)", [(i, f"Dr. Clinician {i}") for i in range(1, 41)])
    visits = []

    def add(patient: int, day: date) -> None:
        visits.append((len(visits) + 1, patient, rnd.randint(1, 40), day.isoformat(), "n" * 400))

    for i in range(120):
        add(SLOW_PATIENT, today - timedelta(days=i * 5 + 1))
    for i in range(30):
        add(SLOW_PATIENT, today.replace(year=today.year - 4) - timedelta(days=i * 7))
    for p in range(1, 401):
        if p != SLOW_PATIENT:
            for _ in range(100):
                add(p, today - timedelta(days=rnd.randint(1, 1500)))
    conn.executemany("INSERT INTO Visits VALUES (?, ?, ?, ?, ?)", visits)
    codes = ["97110", "97124", "97140", "97530", "99213"]
    conn.executemany("INSERT INTO Procedures (VisitId, Code) VALUES (?, ?)",
                     [(v[0], rnd.choice(codes)) for v in visits for _ in range(1 + v[0] % 3)])
    conn.commit()
    conn.close()


class Visit:
    """A visit as an ORM with lazy loading hands it to you: clinician and procedures load on first touch."""

    def __init__(self, conn: sqlite3.Connection, row: sqlite3.Row) -> None:
        self._conn = conn
        self.id, self.patient_id, self.clinician_id = row["Id"], row["PatientId"], row["ClinicianId"]
        self.service_date = date.fromisoformat(row["ServiceDate"])
        self.notes = row["Notes"]

    @property
    def clinician_name(self) -> str:
        return self._conn.execute("SELECT FullName FROM Clinicians WHERE Id = ?", (self.clinician_id,)).fetchone()[0]

    @property
    def procedures(self) -> list[str]:
        return [r[0] for r in self._conn.execute("SELECT Code FROM Procedures WHERE VisitId = ?", (self.id,))]
