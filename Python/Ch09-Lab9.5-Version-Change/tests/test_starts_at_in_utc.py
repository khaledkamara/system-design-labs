"""Part A. The first three fail until StartsAtInUtc is written."""

from datetime import date

from partner_contracts.starts_at_in_utc import StartsAtInUtc
from partner_contracts.versioning import VersionPipeline

API = VersionPipeline([StartsAtInUtc()])
OLD = date(2026, 11, 1)


def current(starts_at: str, zone: str) -> dict:
    return {"id": "apt_9001", "status": "Booked", "clinicName": "Nile Care Smouha",
            "startsAt": starts_at, "clinicTimeZone": zone}


def test_an_old_partner_gets_local_clinic_time_without_an_offset():
    old = API.for_partner(current("2026-12-23T08:30:00+00:00", "Africa/Cairo"), OLD)
    assert old["startTime"] == "2026-12-23T10:30:00"
    assert "startsAt" not in old


def test_each_clinic_uses_its_own_time_zone():
    old = API.for_partner(current("2026-12-23T08:30:00+00:00", "Asia/Riyadh"), OLD)
    assert old["startTime"] == "2026-12-23T11:30:00"


def test_other_fields_are_left_alone():
    old = API.for_partner(current("2026-12-23T08:30:00+00:00", "Africa/Cairo"), OLD)
    assert (old["id"], old["status"], old["clinicName"]) == ("apt_9001", "Booked", "Nile Care Smouha")


def test_a_partner_on_the_current_version_gets_the_current_shape():
    now = API.for_partner(current("2026-12-23T08:30:00+00:00", "Africa/Cairo"), date(2026, 12, 1))
    assert now["startsAt"] == "2026-12-23T08:30:00+00:00"
