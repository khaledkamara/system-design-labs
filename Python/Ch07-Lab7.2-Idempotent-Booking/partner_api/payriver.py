"""Lab 7.2, Part B: the workbook's retry loop, around a payment provider that honours idempotency keys."""

from __future__ import annotations

import time
import uuid
from dataclasses import dataclass
from typing import Protocol


@dataclass(frozen=True)
class ChargeRequest:
    idempotency_key: uuid.UUID
    booking_id: int
    amount: float


@dataclass(frozen=True)
class ChargeResult:
    charge_id: str


class PayRiver(Protocol):
    def charge(self, request: ChargeRequest) -> ChargeResult: ...


@dataclass(frozen=True)
class Booking:
    id: int
    price: float


class PaymentService:
    def __init__(self, pay_river: PayRiver, sleep=time.sleep) -> None:
        self._pay_river, self._sleep = pay_river, sleep

    def charge_for(self, booking: Booking) -> ChargeResult | None:
        for attempt in range(1, 4):
            request = ChargeRequest(
                idempotency_key=uuid.uuid4(),
                booking_id=booking.id,
                amount=booking.price)
            try:
                return self._pay_river.charge(request)
            except TimeoutError:
                self._sleep(0.5 * attempt)
        return None
