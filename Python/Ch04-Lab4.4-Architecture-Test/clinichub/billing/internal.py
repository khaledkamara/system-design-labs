from dataclasses import dataclass
from datetime import date
from uuid import UUID

from clinichub.scheduling.internal import VisitLengthRules


@dataclass
class InvoiceEntity:
    id: UUID
    clinic_id: int
    amount: float
    paid_on: date | None = None


class ClaimCalculator:
    """Prices a claim. Needs to know how long the visit was."""

    def __init__(self, visit_length: VisitLengthRules) -> None:
        self._visit_length = visit_length

    def price_for(self, appointment_id: UUID, price_per_hour: float) -> float:
        return price_per_hour * self._visit_length.minutes_for(appointment_id) / 60
