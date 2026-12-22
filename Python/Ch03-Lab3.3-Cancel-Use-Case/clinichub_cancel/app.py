"""Run it:  python -m clinichub_cancel.app   (POST http://localhost:5081/bookings/cancel/1)"""

from __future__ import annotations

import os

from .old_controller import OldBookingsController, create_tables
from .web import Router


def make_app() -> Router:
    create_tables(os.environ.get("CANCEL_LAB_DB", "cancel-lab.db"))
    router = Router()
    router.add("POST", "/bookings/cancel/{id}", OldBookingsController().cancel)
    return router


if __name__ == "__main__":
    from wsgiref.simple_server import make_server

    with make_server("127.0.0.1", 5081, make_app()) as server:
        server.serve_forever()
