"""Stands in for the outside SMS provider's HTTP API: slow, and sometimes it fails."""

from __future__ import annotations

import random
import time


class SmsProvider:
    def __init__(self, min_delay_ms: int = 300, max_delay_ms: int = 1200, failure_rate: float = 0.1) -> None:
        self.min_delay_ms, self.max_delay_ms, self.failure_rate = min_delay_ms, max_delay_ms, failure_rate
        self.sent: list[tuple[str, str]] = []

    def send(self, phone: str, text: str) -> None:
        time.sleep(random.randint(self.min_delay_ms, max(self.min_delay_ms, self.max_delay_ms)) / 1000)
        if random.random() < self.failure_rate:
            raise ConnectionError("SMS provider: 503 Service Unavailable")
        self.sent.append((phone, text))
