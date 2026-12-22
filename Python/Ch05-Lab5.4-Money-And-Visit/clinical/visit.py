"""Part C. The Visit aggregate in the Clinical context. Its invariants: procedures are added only while the visit is
open; a visit is completed only if it has at least one procedure; a completed visit is amended only with a reason,
and every amendment is recorded; completing records VisitCompleted.
The methods below are a suggested shape: change them if your design needs to, and update the tests to match.
Raise RuleBroken when a rule is broken and ValueError for a bad argument."""

from __future__ import annotations

from dataclasses import dataclass
from datetime import date, datetime
from enum import Enum
from uuid import UUID


class RuleBroken(Exception):
    pass


class VisitStatus(Enum):
    OPEN = "open"
    COMPLETED = "completed"


@dataclass(frozen=True)
class Amendment:
    reason: str
    added: str
    at: datetime


@dataclass(frozen=True)
class VisitCompleted:
    """Recorded when a visit is completed. Lab 5.5 Part B asks which fields it should carry."""
    visit_id: UUID


class Visit:
    def __init__(self, id: UUID, appointment_id: UUID, patient_id: UUID, service_date: date) -> None:
        self.id, self.appointment_id, self.patient_id, self.service_date = id, appointment_id, patient_id, service_date
        self.status = VisitStatus.OPEN

    @property
    def procedures(self) -> tuple[str, ...]:
        raise NotImplementedError("Lab 5.4 Part C")

    @property
    def amendments(self) -> tuple[Amendment, ...]:
        raise NotImplementedError("Lab 5.4 Part C")

    @property
    def domain_events(self) -> tuple[object, ...]:
        raise NotImplementedError("Lab 5.4 Part C")

    def add_procedure(self, code: str) -> None:
        raise NotImplementedError("Lab 5.4 Part C")

    def complete(self, at: datetime) -> None:
        raise NotImplementedError("Lab 5.4 Part C")

    def amend(self, added: str, reason: str, at: datetime) -> None:
        raise NotImplementedError("Lab 5.4 Part C")
