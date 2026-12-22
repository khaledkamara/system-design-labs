"""The cancel action from ClinicHub's old controller (workbook Lab 3.3), in Python, on SQLite.
Pin down what it does with characterisation tests before you change a line."""

from __future__ import annotations

import os
import sqlite3
import urllib.request
from datetime import datetime, timedelta, timezone

from .web import Request, Response

NILE_CARE_ID = 1


class OldBookingsController:
    def __init__(self) -> None:
        self._db = os.environ.get("CANCEL_LAB_DB", "cancel-lab.db")
        self._sms_url = os.environ.get("SMS_URL", "http://localhost:5999/sms")

    def cancel(self, request: Request) -> Response:
        id = int(request.params["id"])
        conn = sqlite3.connect(self._db)
        conn.row_factory = sqlite3.Row
        b = conn.execute("SELECT * FROM Bookings WHERE Id = ?", (id,)).fetchone()
        if b is None:
            return Response(404)
        if b["Status"] == "Cancelled":
            return Response(400, "Already cancelled")
        no_show_hours = 4 if b["ChainId"] == NILE_CARE_ID else 2
        start_utc = datetime.fromisoformat(b["StartUtc"])
        status = "NoShow" if datetime.now(timezone.utc) > start_utc - timedelta(hours=no_show_hours) else "Cancelled"
        conn.execute("UPDATE Bookings SET Status = ? WHERE Id = ?", (status, id))
        conn.commit()
        urllib.request.urlopen(self._sms_url, f"Your visit on {start_utc:%d %b %H:%M} is cancelled".encode())
        return Response(200, {"status": status})


def create_tables(path: str) -> None:
    with sqlite3.connect(path) as conn:
        conn.execute("CREATE TABLE IF NOT EXISTS Bookings (Id INTEGER PRIMARY KEY AUTOINCREMENT, ChainId INTEGER NOT NULL, "
                     "PatientId INTEGER NOT NULL, StartUtc TEXT NOT NULL, Status TEXT NOT NULL)")
