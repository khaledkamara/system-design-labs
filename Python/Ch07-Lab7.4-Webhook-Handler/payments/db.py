"""Payments' own SQLite database: payment attempts, and events raised for a person to review."""

from __future__ import annotations

import sqlite3
from enum import Enum


class AttemptState(Enum):
    CREATED = "Created"
    SUBMITTED = "Submitted"
    SUCCEEDED = "Succeeded"
    FAILED = "Failed"
    UNKNOWN = "Unknown"
    REFUNDED = "Refunded"


class PaymentsDb:
    def __init__(self, path: str) -> None:
        self.path = path

    def open(self) -> sqlite3.Connection:
        return sqlite3.connect(self.path)

    def create(self) -> None:
        with self.open() as conn:
            conn.executescript("""
                CREATE TABLE IF NOT EXISTS PaymentAttempts (Id TEXT PRIMARY KEY, State TEXT NOT NULL);
                CREATE TABLE IF NOT EXISTS Reviews (Id INTEGER PRIMARY KEY AUTOINCREMENT, AttemptId TEXT, EventId TEXT,
                                                    Reason TEXT);
            """)
            # Add the table your handler needs to remember which events it has handled.

    def add_attempt(self, attempt_id: str, state: AttemptState) -> None:
        with self.open() as conn:
            conn.execute("INSERT INTO PaymentAttempts VALUES (?, ?)", (attempt_id, state.value))

    def state_of(self, attempt_id: str) -> AttemptState:
        with self.open() as conn:
            return AttemptState(conn.execute("SELECT State FROM PaymentAttempts WHERE Id = ?", (attempt_id,)).fetchone()[0])

    def reviews_for(self, attempt_id: str) -> int:
        with self.open() as conn:
            return conn.execute("SELECT COUNT(*) FROM Reviews WHERE AttemptId = ?", (attempt_id,)).fetchone()[0]
