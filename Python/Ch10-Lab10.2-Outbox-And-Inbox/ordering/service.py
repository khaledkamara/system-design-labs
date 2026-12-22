"""Part A: Ordering's place_order, as the workbook prints it (in C#). Find the problem and rewrite it with an outbox."""

from __future__ import annotations

import sqlite3
import uuid
from datetime import datetime, timezone

from messaging.bus import FakeBroker, Message, OrderPlaced


class OrderingDb:
    """Ordering's own database. Add what the outbox needs."""

    def __init__(self, path: str) -> None:
        self.path = path
        with self.open() as conn:
            conn.execute("CREATE TABLE IF NOT EXISTS Orders (Id TEXT PRIMARY KEY, CustomerId TEXT NOT NULL, "
                         "Total REAL NOT NULL, PlacedAt TEXT NOT NULL)")

    def open(self) -> sqlite3.Connection:
        return sqlite3.connect(self.path)


class OrderService:
    def __init__(self, db: OrderingDb, bus: FakeBroker) -> None:
        self._db, self._bus = db, bus

    def place_order(self, customer_id: str, total: float) -> str:
        order_id = str(uuid.uuid4())
        with self._db.open() as conn:
            conn.execute("INSERT INTO Orders VALUES (?, ?, ?, ?)",
                         (order_id, customer_id, total, datetime.now(timezone.utc).isoformat()))
        self._bus.publish(Message.for_(OrderPlaced(order_id, customer_id, total)))
        return order_id


class OutboxRelay:
    """Part A, step 2: publishes what the outbox holds. Returns how many messages it published."""

    def __init__(self, db: OrderingDb, bus: FakeBroker) -> None:
        self._db, self._bus = db, bus

    def publish_pending(self) -> int:
        raise NotImplementedError("Lab 10.2 Part A: write the relay")
