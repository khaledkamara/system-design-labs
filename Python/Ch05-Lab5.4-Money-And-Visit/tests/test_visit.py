"""Part C's invariants. These fail until the Visit aggregate is written."""

from datetime import date, datetime, timedelta, timezone
from uuid import uuid4

import pytest

from clinical.visit import RuleBroken, Visit, VisitCompleted, VisitStatus

NOW = datetime(2026, 12, 22, 10, 0, tzinfo=timezone(timedelta(hours=2)))


def new_visit() -> Visit:
    return Visit(uuid4(), uuid4(), uuid4(), date(2026, 12, 22))


def test_procedures_are_added_while_the_visit_is_open():
    visit = new_visit()
    visit.add_procedure("97110")
    assert visit.procedures == ("97110",)


def test_a_visit_without_procedures_cannot_be_completed():
    with pytest.raises(RuleBroken):
        new_visit().complete(NOW)


def test_completing_records_one_visit_completed_event():
    visit = new_visit()
    visit.add_procedure("97110")
    visit.complete(NOW)
    assert visit.status is VisitStatus.COMPLETED
    assert [e for e in visit.domain_events if isinstance(e, VisitCompleted)] == [VisitCompleted(visit.id)]


def test_a_completed_visit_takes_no_new_procedures():
    visit = new_visit()
    visit.add_procedure("97110")
    visit.complete(NOW)
    with pytest.raises(RuleBroken):
        visit.add_procedure("97124")


def test_a_completed_visit_is_amended_only_with_a_reason_and_each_amendment_is_kept():
    visit = new_visit()
    visit.add_procedure("97110")
    visit.complete(NOW)
    with pytest.raises(ValueError):
        visit.amend("97124", "  ", NOW)
    visit.amend("97124", "Doctor added massage after review", NOW + timedelta(hours=1))
    assert visit.procedures == ("97110", "97124")
    assert len(visit.amendments) == 1 and visit.amendments[0].added == "97124"


def test_procedures_cannot_be_changed_from_outside():
    visit = new_visit()
    visit.add_procedure("97110")
    with pytest.raises((AttributeError, TypeError)):
        visit.procedures.append("99999")   # a tuple has no append
