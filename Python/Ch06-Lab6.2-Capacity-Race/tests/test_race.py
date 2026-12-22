from concurrent.futures import ThreadPoolExecutor

import pytest

from capacity_race.sessions import CheckThenActBooker, ConditionalUpdateBooker, SessionStore


@pytest.fixture
def store(tmp_path):
    return SessionStore(str(tmp_path / "race.db"))


def test_check_then_act_sells_the_last_place_twice(store):
    store.reset(session_id=10, capacity=1)
    booker = CheckThenActBooker(store, pause_seconds=0.3)
    with ThreadPoolExecutor(2) as pool:
        results = list(pool.map(booker.try_take_place, [10, 10]))

    assert results == [True, True]        # both receptionists were told yes...
    assert store.booked_in(10) == 2       # ...and a session with one place now has two patients


def test_the_conditional_update_never_oversells(store):
    store.reset(session_id=20, capacity=3)
    booker = ConditionalUpdateBooker(store)
    with ThreadPoolExecutor(20) as pool:
        results = list(pool.map(booker.try_take_place, [20] * 20))

    assert results.count(True) == 3       # exactly three are told yes
    assert store.booked_in(20) == 3       # and the table agrees
