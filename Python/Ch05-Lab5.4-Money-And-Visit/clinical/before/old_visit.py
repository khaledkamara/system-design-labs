"""Part B: the first version of a visit (the workbook prints it in C#). Find at least four problems."""

from dataclasses import dataclass, field
from datetime import datetime
from uuid import UUID


@dataclass
class Booking:          # the Scheduling booking
    id: int
    status: str


@dataclass
class Procedure:
    code: str


@dataclass
class OldVisit:
    id: UUID
    booking: Booking
    patient_id: UUID
    status: str = "Open"
    procedures: list[Procedure] = field(default_factory=list)
    total_price: float = 0.0
    service_date: datetime | None = None


# elsewhere, in a controller:
#     visit.procedures.append(Procedure("97110"))
#     visit.status = "Completed"
#     session.commit()
