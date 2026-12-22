"""Each test signs in as someone and tries what an attacker would. At the start five fail, one for each open
endpoint, and the endpoint 6 test passes. "Denied" means 403 or 404; 404 is the better answer for another tenant's
data, because it reveals nothing."""

import pytest

from scheduling_api.app import make_app
from wsgi_client import call


@pytest.fixture
def app():
    return make_app()


def as_(app, user: str, tenant: int, role: str):
    return lambda method, url: call(app, method, url, headers={"Authorization": f"Demo {user};{tenant};{role}"})


def rahma_receptionist(app):        # tenant 2. Nile Care is tenant 1.
    return as_(app, "rh_reception", 2, "Receptionist")


def assert_denied(result):
    assert result.status in (403, 404), f"Expected 403 or 404, got {result.status}: {result.text}"


def test_endpoint1_another_tenants_clinic_is_not_listed(app):
    assert_denied(rahma_receptionist(app)("GET", "/appointments?clinicId=12"))


def test_endpoint2_another_tenants_patient_is_not_shown(app):
    assert_denied(rahma_receptionist(app)("GET", "/patients/501"))


def test_endpoint3_counting_down_export_ids_finds_nothing_that_is_not_yours(app):
    manager = as_(app, "rh_manager", 2, "Manager")       # owns export 2; exports 1 and 3 are Nile Care's
    assert manager("GET", "/exports/2/file").status == 200
    assert_denied(manager("GET", "/exports/1/file"))


def test_endpoint4_a_user_who_may_not_cancel_cannot_cancel_by_calling_the_api(app):
    assert_denied(as_(app, "pt_mariam", 1, "Patient")("POST", "/appointments/9002/cancel"))
    assert_denied(rahma_receptionist(app)("POST", "/appointments/9001/cancel"))


def test_endpoint5_admin_settings_need_a_signed_in_administrator(app):
    assert call(app, "GET", "/admin/settings").status == 401
    assert_denied(rahma_receptionist(app)("GET", "/admin/settings"))


def test_endpoint6_a_patient_sees_only_her_own_appointments(app):
    body = as_(app, "pt_nour", 2, "Patient")("GET", "/me/appointments").text
    assert "9101" in body and "9001" not in body
