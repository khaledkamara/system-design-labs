"""ClinicHub's database as Chapter 1 finds it: one SQLite file. ChainId is the clinic chain (the tenant)."""

from __future__ import annotations

import sqlite3
from datetime import datetime, timedelta, timezone

NILE_CARE = 1
RAHMA = 2


def connect(path: str) -> sqlite3.Connection:
    conn = sqlite3.connect(path, check_same_thread=False)
    conn.row_factory = sqlite3.Row
    return conn


def create_and_seed(path: str, now: datetime | None = None) -> None:
    now = now or datetime.now(timezone.utc)
    with connect(path) as conn:
        conn.executescript("""
            CREATE TABLE IF NOT EXISTS Patients (Id INTEGER PRIMARY KEY, ChainId INTEGER, FullName TEXT, Phone TEXT);
            CREATE TABLE IF NOT EXISTS Sessions (Id INTEGER PRIMARY KEY, ChainId INTEGER, DoctorId INTEGER,
                                                 StartUtc TEXT, Minutes INTEGER, Capacity INTEGER);
            CREATE TABLE IF NOT EXISTS Bookings (Id INTEGER PRIMARY KEY AUTOINCREMENT, ChainId INTEGER, SessionId INTEGER,
                                                 PatientId INTEGER, StartUtc TEXT, Status TEXT);
        """)
        if conn.execute("SELECT COUNT(*) FROM Patients").fetchone()[0]:
            return
        conn.executemany("INSERT INTO Patients VALUES (?, ?, ?, ?)", [
            (1, NILE_CARE, "Mariam Hassan", "+201000000001"),
            (2, NILE_CARE, "Youssef Ali", "+201000000002"),
            (3, RAHMA, "Nour Ibrahim", "+201000000003"),
        ])
        tomorrow = (now + timedelta(days=1)).replace(hour=0, minute=0, second=0, microsecond=0)
        conn.executemany("INSERT INTO Sessions VALUES (?, ?, ?, ?, ?, ?)", [
            (1, NILE_CARE, 1, (tomorrow + timedelta(hours=8.5)).isoformat(), 30, 1),
            (2, NILE_CARE, 1, (tomorrow + timedelta(hours=9)).isoformat(), 30, 1),
            (3, NILE_CARE, 2, (tomorrow + timedelta(hours=10)).isoformat(), 60, 4),
            (4, RAHMA, 3, (tomorrow + timedelta(hours=7)).isoformat(), 30, 1),
        ])
