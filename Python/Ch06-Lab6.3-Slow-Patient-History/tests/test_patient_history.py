from datetime import date

import pytest

from history.db import SLOW_PATIENT, QueryLog, connect, create
from history.page import PatientHistoryPage


@pytest.fixture(scope="module")
def path(tmp_path_factory):
    p = str(tmp_path_factory.mktemp("history") / "history.db")
    create(p, date.today())
    return p


def load(path):
    log = QueryLog()
    rows = PatientHistoryPage(connect(path, log)).load(SLOW_PATIENT)
    return rows, log


def test_the_page_shows_the_last_two_years_newest_first_with_names_and_codes(path):
    # Passes now. Must still pass after your rewrite: the page shows the same thing, only faster.
    rows, _ = load(path)
    assert len(rows) == 120
    assert [r.service_date for r in rows] == sorted((r.service_date for r in rows), reverse=True)
    assert all(r.clinician.startswith("Dr. ") and r.procedure_codes for r in rows)
    assert sum(len(r.procedure_codes) for r in rows) == 240


def test_the_page_sends_at_most_two_sql_statements(path):
    # Fails now. Step 3: one projection, so a handful of statements instead of two per visit.
    _, log = load(path)
    assert len(log.statements) <= 2, f"The page sent {len(log.statements)} SQL statements."


def test_the_date_condition_is_sargable(path):
    # Fails now. Step 3: a condition the index can use, with no function wrapped around the column.
    _, log = load(path)
    assert not any("strftime" in s.lower() for s in log.statements)
