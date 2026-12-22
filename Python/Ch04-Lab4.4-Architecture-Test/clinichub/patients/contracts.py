from dataclasses import dataclass
from typing import Protocol


@dataclass(frozen=True)
class PatientContact:
    patient_id: int
    phone: str
    preferred_language: str


class Patients(Protocol):
    def contact_of(self, patient_id: int) -> PatientContact | None: ...
