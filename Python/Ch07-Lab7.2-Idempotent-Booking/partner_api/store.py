from __future__ import annotations

import sqlite3


class BookingStore:
    def __init__(self, path: str) -> None:
        self.path = path

    def open(self) -> sqlite3.Connection:
        conn = sqlite3.connect(self.path, timeout=30)
        conn.row_factory = sqlite3.Row
        return conn

    def create_tables(self) -> None:
        with self.open() as conn:
            conn.execute("CREATE TABLE IF NOT EXISTS Bookings (Id INTEGER PRIMARY KEY AUTOINCREMENT, "
                         "PatientId INTEGER NOT NULL, SlotId INTEGER NOT NULL, "
                         "CreatedAt TEXT NOT NULL DEFAULT (datetime('now')))")
            # Add the tables your idempotency design needs here.

    def insert(self, patient_id: int, slot_id: int) -> int:
        with self.open() as conn:
            return conn.execute("INSERT INTO Bookings (PatientId, SlotId) VALUES (?, ?)", (patient_id, slot_id)).lastrowid

    def for_patient(self, patient_id: int) -> list[dict]:
        with self.open() as conn:
            return [dict(r) for r in conn.execute("SELECT Id, PatientId, SlotId FROM Bookings WHERE PatientId = ?",
                                                  (patient_id,))]
