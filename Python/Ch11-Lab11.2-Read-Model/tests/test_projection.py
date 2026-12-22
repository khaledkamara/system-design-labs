"""These fail until the read model is built."""

from datetime import date, datetime, timedelta, timezone
from itertools import count
from uuid import uuid4

import pytest

from reporting.events import AppointmentBooked, AppointmentCancelled, ChargeCreated, ChargeRefunded
from reporting.projection import ClinicDayProjection

DAY = date(2026, 12, 23)
TEN_THIRTY = datetime(2026, 12, 23, 10, 30, tzinfo=timezone(timedelta(hours=2)))   # Cairo


@pytest.fixture
def projection(tmp_path):
    p = ClinicDayProjection(str(tmp_path / "reporting.db"))
    p.create_tables()
    return p


offsets = count(1)


def test_a_booking_then_a_cancellation_counts_one_of_each(projection):
    appointment = uuid4()
    projection.handle(AppointmentBooked(uuid4(), next(offsets), 1, appointment, TEN_THIRTY))
    projection.handle(AppointmentCancelled(uuid4(), next(offsets), 1, appointment, TEN_THIRTY, TEN_THIRTY - timedelta(hours=5)))
    row = projection.get(1, DAY)
    assert (row.booked, row.cancelled) == (1, 1)


def test_a_cancellation_received_twice_counts_once(projection):
    appointment = uuid4()
    cancelled = AppointmentCancelled(uuid4(), next(offsets), 1, appointment, TEN_THIRTY, TEN_THIRTY - timedelta(hours=5))
    projection.handle(AppointmentBooked(uuid4(), next(offsets), 1, appointment, TEN_THIRTY))
    projection.handle(cancelled)
    projection.handle(cancelled)
    assert projection.get(1, DAY).cancelled == 1


def test_revenue_is_charges_minus_refunds(projection):
    projection.handle(ChargeCreated(uuid4(), next(offsets), 1, uuid4(), 500, TEN_THIRTY))
    charge = uuid4()
    projection.handle(ChargeCreated(uuid4(), next(offsets), 1, charge, 300, TEN_THIRTY))
    projection.handle(ChargeRefunded(uuid4(), next(offsets), 1, charge, 300, TEN_THIRTY + timedelta(hours=1)))
    assert projection.get(1, DAY).revenue == 500


def test_clinics_and_days_are_kept_apart(projection):
    projection.handle(AppointmentBooked(uuid4(), next(offsets), 1, uuid4(), TEN_THIRTY))
    projection.handle(AppointmentBooked(uuid4(), next(offsets), 2, uuid4(), TEN_THIRTY))
    projection.handle(AppointmentBooked(uuid4(), next(offsets), 1, uuid4(), TEN_THIRTY + timedelta(days=1)))
    assert projection.get(1, DAY).booked == 1
    assert projection.get(2, DAY).booked == 1
    assert projection.get(3, DAY).booked == 0
