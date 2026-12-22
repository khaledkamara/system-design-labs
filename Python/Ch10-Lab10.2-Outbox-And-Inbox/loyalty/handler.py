"""Part B: one point for every full 10 of the order total. The broker delivers at least once, so the same message
can arrive more than once; a repeat must add no points."""

from __future__ import annotations

import sqlite3

from messaging.bus import Message


class LoyaltyDb:
    """The Loyalty service's own database. Add what the inbox needs."""

    def __init__(self, path: str) -> None:
        self.path = path
        with self.open() as conn:
            conn.execute("CREATE TABLE IF NOT EXISTS CustomerPoints (CustomerId TEXT PRIMARY KEY, Points INTEGER NOT NULL)")

    def open(self) -> sqlite3.Connection:
        return sqlite3.connect(self.path)

    def points_of(self, customer_id: str) -> int:
        with self.open() as conn:
            row = conn.execute("SELECT Points FROM CustomerPoints WHERE CustomerId = ?", (customer_id,)).fetchone()
            return row[0] if row else 0


class OrderPlacedHandler:
    def __init__(self, db: LoyaltyDb) -> None:
        self._db = db

    def handle(self, message: Message) -> None:
        raise NotImplementedError("Lab 10.2 Part B: write the inbox handler")
