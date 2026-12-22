"""Lab 6.2, hands-on: two receptionists try to take the last place in a session at the same moment.
Run it:  python -m capacity_race"""

import tempfile
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path

from .sessions import CheckThenActBooker, ConditionalUpdateBooker, SessionStore

store = SessionStore(str(Path(tempfile.gettempdir()) / "capacity-race-python.db"))

for name, booker in (("Check, then act (pause 0.5 s)", CheckThenActBooker(store, 0.5)),
                     ("Single conditional UPDATE", ConditionalUpdateBooker(store))):
    store.reset(session_id=1, capacity=1)
    print(f"\n{name}: one place left, two receptionists click at once")
    try:
        with ThreadPoolExecutor(2) as pool:
            a, b = pool.map(booker.try_take_place, [1, 1])
        print(f"  receptionist A got a place: {a}\n  receptionist B got a place: {b}")
        print(f"  places taken: {store.booked_in(1)} of 1")
    except NotImplementedError as e:
        print(f"  not written yet: {e}")
