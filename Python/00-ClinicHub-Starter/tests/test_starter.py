"""What the starter promises. These pass from the start; the labs build on them."""

import pytest

from clinichub.app import make_app
from clinichub.sms import SmsProvider
from wsgi_client import call


@pytest.fixture
def app(tmp_path):
    return make_app(str(tmp_path / "clinichub.db"), SmsProvider(min_delay_ms=1, max_delay_ms=2, failure_rate=0))


def test_booking_returns_the_time_of_every_hop(app):
    response = call(app, "POST", "/api/bookings", {"sessionId": 3, "patientId": 1})

    assert response.status == 200
    assert "db: insert booking" in response.headers["Server-Timing"]
    assert "sms: send confirmation" in response.headers["Server-Timing"]


def test_a_full_session_is_refused(app):
    first = call(app, "POST", "/api/bookings", {"sessionId": 2, "patientId": 1})
    second = call(app, "POST", "/api/bookings", {"sessionId": 2, "patientId": 2})

    assert (first.status, second.status) == (200, 409)


def test_a_settings_screen_shows_only_the_callers_chain(app):
    nile_care = call(app, "GET", "/api/crud/insurance-companies", headers={"X-Chain": "1"}).json()
    assert [i["name"] for i in nile_care["items"]] == ["Delta Care", "Misr Health"]

    # Rahma asks for Nile Care's insurer by id: 404, so the engine doesn't even reveal it exists.
    assert call(app, "GET", "/api/crud/insurance-companies/1", headers={"X-Chain": "2"}).status == 404
