"""A test database with one table: each session has a capacity and a count of places taken."""

from __future__ import annotations

import sqlite3
import time


class SessionStore:
    def __init__(self, path: str) -> None:
        self.path = path

    def open(self) -> sqlite3.Connection:
        conn = sqlite3.connect(self.path, timeout=30, isolation_level=None, check_same_thread=False)  # autocommit
        conn.execute("PRAGMA busy_timeout = 30000")
        return conn

    def reset(self, session_id: int, capacity: int) -> None:
        with self.open() as conn:
            conn.execute("PRAGMA journal_mode = WAL")
            conn.execute("CREATE TABLE IF NOT EXISTS Sessions (Id INTEGER PRIMARY KEY, Capacity INTEGER NOT NULL, "
                         "Booked INTEGER NOT NULL)")
            conn.execute("DELETE FROM Sessions WHERE Id = ?", (session_id,))
            conn.execute("INSERT INTO Sessions (Id, Capacity, Booked) VALUES (?, ?, 0)", (session_id, capacity))

    def booked_in(self, session_id: int) -> int:
        with self.open() as conn:
            return conn.execute("SELECT Booked FROM Sessions WHERE Id = ?", (session_id,)).fetchone()[0]


class CheckThenActBooker:
    """The pattern that breaks: read the capacity, decide, then write. The pause stands in for everything that
    happens between the two steps in real code (validation, an insurance check, a slow network)."""

    def __init__(self, store: SessionStore, pause_seconds: float) -> None:
        self.store, self.pause_seconds = store, pause_seconds

    def try_take_place(self, session_id: int) -> bool:
        conn = self.store.open()
        try:
            capacity, booked = conn.execute("SELECT Capacity, Booked FROM Sessions WHERE Id = ?", (session_id,)).fetchone()
            if booked >= capacity:
                return False
            time.sleep(self.pause_seconds)
            conn.execute("UPDATE Sessions SET Booked = Booked + 1 WHERE Id = ?", (session_id,))
            return True
        finally:
            conn.close()


class ConditionalUpdateBooker:
    """Your guard: one statement that checks and writes at once, so the database decides who gets the last place.
    The caller learns the answer from the number of rows the statement changed (cursor.rowcount)."""

    def __init__(self, store: SessionStore) -> None:
        self.store = store

    def try_take_place(self, session_id: int) -> bool:
        raise NotImplementedError("Lab 6.2: write the single conditional UPDATE")
