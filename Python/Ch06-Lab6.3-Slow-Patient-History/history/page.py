"""The "Patient history" page (workbook Lab 6.3). Rewrite load() as one projection with a sargable condition.
The rows it returns must stay the same."""

from __future__ import annotations

import sqlite3
from dataclasses import dataclass
from datetime import date

from .db import Visit


@dataclass(frozen=True)
class HistoryRow:
    service_date: date
    clinician: str
    procedure_codes: tuple[str, ...]


class PatientHistoryPage:
    def __init__(self, conn: sqlite3.Connection) -> None:
        self._conn = conn

    def load(self, patient_id: int) -> list[HistoryRow]:
        visits = [Visit(self._conn, row) for row in self._conn.execute(
            "SELECT v.* FROM Visits v "
            "WHERE v.PatientId = ? AND CAST(strftime('%Y', v.ServiceDate) AS INTEGER) >= ? "
            "ORDER BY v.ServiceDate DESC",
            (patient_id, date.today().year - 2))]

        return [HistoryRow(v.service_date,
                           v.clinician_name,             # lazy loading
                           tuple(v.procedures))          # lazy loading
                for v in visits]
