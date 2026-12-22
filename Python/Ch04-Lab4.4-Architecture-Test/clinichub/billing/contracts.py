from dataclasses import dataclass
from datetime import date
from typing import Protocol
from uuid import UUID


class Billing(Protocol):
    def total_for_visit(self, visit_id: UUID) -> float: ...


@dataclass(frozen=True)
class InvoicePaid:
    invoice_id: UUID
    clinic_id: int
    amount: float
    paid_on: date
