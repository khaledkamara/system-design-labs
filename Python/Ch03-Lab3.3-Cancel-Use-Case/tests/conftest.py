"""Runs the old controller for characterisation tests: a fresh SQLite file, and a fake SMS provider listening on a
real local port (the old code opens its own HTTP connection, so nothing can be swapped in)."""

from __future__ import annotations

import sqlite3
import threading
from datetime import datetime
from http.server import BaseHTTPRequestHandler, HTTPServer

import pytest

from clinichub_cancel.app import make_app


class OldController:
    def __init__(self, app, db_path: str, sms_texts: list[str]) -> None:
        self.app, self.db_path, self.sms_texts = app, db_path, sms_texts

    def seed_booking(self, chain_id: int, start_utc: datetime, status: str = "Booked", patient_id: int = 1) -> int:
        """Puts a booking straight into the table and returns its id. Give start_utc a time zone (UTC)."""
        with sqlite3.connect(self.db_path) as conn:
            return conn.execute("INSERT INTO Bookings (ChainId, PatientId, StartUtc, Status) VALUES (?, ?, ?, ?)",
                                (chain_id, patient_id, start_utc.isoformat(), status)).lastrowid

    def status_of(self, booking_id: int) -> str:
        with sqlite3.connect(self.db_path) as conn:
            return conn.execute("SELECT Status FROM Bookings WHERE Id = ?", (booking_id,)).fetchone()[0]


@pytest.fixture
def old(tmp_path, monkeypatch):
    texts: list[str] = []

    class Sms(BaseHTTPRequestHandler):
        def do_POST(self):
            texts.append(self.rfile.read(int(self.headers["Content-Length"])).decode())
            self.send_response(200)
            self.end_headers()

        def log_message(self, *args):
            pass

    server = HTTPServer(("127.0.0.1", 0), Sms)
    threading.Thread(target=server.serve_forever, daemon=True).start()
    db_path = str(tmp_path / "cancel.db")
    monkeypatch.setenv("CANCEL_LAB_DB", db_path)
    monkeypatch.setenv("SMS_URL", f"http://127.0.0.1:{server.server_port}/sms")
    yield OldController(make_app(), db_path, texts)
    server.shutdown()
