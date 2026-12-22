from dataclasses import dataclass
from datetime import datetime
from typing import Protocol
from uuid import UUID


class Scheduling(Protocol):
    def book(self, session_id: int, patient_id: int) -> UUID: ...


@dataclass(frozen=True)
class AppointmentBooked:
    appointment_id: UUID
    clinic_id: int
    patient_id: int
    starts_at: datetime
