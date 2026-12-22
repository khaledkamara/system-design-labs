"""Lab 11.2. Builds the dashboard's read model from the events, in Reporting's own SQLite database.
Step 1: design the table (create it in create_tables). Step 2: the AppointmentCancelled handler, safe to receive
twice. The other events are here so the dashboard is complete. Days are the clinic's calendar day; the lab's clinics
are all in Egypt (Africa/Cairo)."""

from __future__ import annotations

import sqlite3
from dataclasses import dataclass
from datetime import date

from .events import IntegrationEvent


@dataclass(frozen=True)
class ClinicDay:
    """One row of the managers' dashboard: one clinic, one day."""
    clinic_id: int
    day: date
    booked: int
    cancelled: int
    checked_in: int
    revenue: float


class ClinicDayProjection:
    def __init__(self, path: str) -> None:
        self.path = path

    def open(self) -> sqlite3.Connection:
        return sqlite3.connect(self.path)

    def create_tables(self) -> None:
        raise NotImplementedError("Lab 11.2 step 1: design the read model's table")

    def handle(self, event: IntegrationEvent) -> None:
        raise NotImplementedError("Lab 11.2 step 2: write the handlers")

    def get(self, clinic_id: int, day: date) -> ClinicDay:
        """The dashboard's row for one clinic and day (zeros when nothing happened)."""
        raise NotImplementedError("Lab 11.2")
