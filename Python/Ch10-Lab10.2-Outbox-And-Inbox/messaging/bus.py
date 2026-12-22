"""What travels on the broker, a broker you can switch off, and the event Ordering publishes."""

from __future__ import annotations

import json
import uuid
from dataclasses import asdict, dataclass


@dataclass(frozen=True)
class Message:
    """An id that stays the same on every redelivery, a type and a JSON body."""
    id: str
    type: str
    body: str

    @staticmethod
    def for_(payload: object, message_id: str | None = None) -> "Message":
        return Message(message_id or str(uuid.uuid4()), type(payload).__name__, json.dumps(asdict(payload)))

    def read(self) -> dict:
        return json.loads(self.body)


@dataclass(frozen=True)
class OrderPlaced:
    order_id: str
    customer_id: str
    total: float


class FakeBroker:
    """A broker you can switch off, like the real one during its weekly restart."""

    def __init__(self) -> None:
        self.is_down = False
        self.published: list[Message] = []

    def publish(self, message: Message) -> None:
        if self.is_down:
            raise ConnectionError("Broker unreachable")
        self.published.append(message)
