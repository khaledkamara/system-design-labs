"""Part A, made real. The first three fail until POST /bookings honours the Idempotency-Key header."""

import pytest

from partner import PartnerSoftware
from partner_api.app import make_app
from wsgi_client import call


@pytest.fixture
def app(tmp_path):
    return make_app(str(tmp_path / "partner.db"))


def bookings_for(app, patient_id):
    return len(call(app, "GET", f"/bookings?patientId={patient_id}").json())


def test_a_retry_after_a_lost_reply_makes_one_booking(app):
    response = PartnerSoftware(app, lost_replies=2).book({"patientId": 101, "slotId": 5}, "nile-call-centre-0001")
    assert 200 <= response.status < 300
    assert bookings_for(app, 101) == 1


def test_a_repeat_gets_the_same_booking_back(app):
    partner = PartnerSoftware(app)
    first = partner.book({"patientId": 102, "slotId": 6}, "nile-call-centre-0002")
    again = partner.book({"patientId": 102, "slotId": 6}, "nile-call-centre-0002")
    assert first.json()["id"] == again.json()["id"]
    assert bookings_for(app, 102) == 1


def test_the_same_key_with_a_different_booking_is_refused(app):
    partner = PartnerSoftware(app)
    assert partner.book({"patientId": 103, "slotId": 7}, "nile-call-centre-0003").status < 300
    other = partner.book({"patientId": 104, "slotId": 8}, "nile-call-centre-0003")
    assert 400 <= other.status < 500       # which 4xx, and what the body says, is your design
    assert bookings_for(app, 104) == 0


def test_different_keys_are_different_bookings(app):
    partner = PartnerSoftware(app)
    assert partner.book({"patientId": 105, "slotId": 9}, "nile-call-centre-0004").status == 201
    partner.book({"patientId": 105, "slotId": 10}, "nile-call-centre-0005")
    assert bookings_for(app, 105) == 2
