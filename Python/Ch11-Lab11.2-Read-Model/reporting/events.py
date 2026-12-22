"""The integration events the managers' dashboard is built from (Lab 11.2). event_id is unique per event and stays
the same if the log delivers it again. offset is the event's position in its partition of the log."""

from __future__ import annotations

from dataclasses import dataclass
from datetime import datetime
from uuid import UUID


@dataclass(frozen=True)
class IntegrationEvent:
    event_id: UUID
    offset: int
    clinic_id: int


@dataclass(frozen=True)
class AppointmentBooked(IntegrationEvent):
    appointment_id: UUID
    starts_at: datetime


@dataclass(frozen=True)
class AppointmentCancelled(IntegrationEvent):
    appointment_id: UUID
    starts_at: datetime
    cancelled_at: datetime


@dataclass(frozen=True)
class PatientCheckedIn(IntegrationEvent):
    appointment_id: UUID
    at: datetime


@dataclass(frozen=True)
class ChargeCreated(IntegrationEvent):
    charge_id: UUID
    amount: float
    at: datetime


@dataclass(frozen=True)
class ChargeRefunded(IntegrationEvent):
    charge_id: UUID
    amount: float
    at: datetime
