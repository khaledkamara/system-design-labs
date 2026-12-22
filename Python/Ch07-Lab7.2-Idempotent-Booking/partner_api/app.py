"""ClinicHub's public API for partner call centres (Lab 7.2, Part A).  Run it: python -m partner_api.app"""

from __future__ import annotations

from .store import BookingStore
from .web import Request, Response, Router


def make_app(db_path: str) -> Router:
    store = BookingStore(db_path)
    store.create_tables()
    router = Router()

    def create_booking(request: Request) -> Response:
        # Not idempotent: every call makes a new booking, however many times the partner sends the same one.
        # The partner's software sends an Idempotency-Key header (request.headers["idempotency-key"]);
        # nothing reads it yet.
        body = request.body or {}
        booking_id = store.insert(body["patientId"], body["slotId"])
        return Response(201, {"id": booking_id, "patientId": body["patientId"], "slotId": body["slotId"],
                              "status": "Booked"}, [("Location", f"/bookings/{booking_id}")])

    router.add("POST", "/bookings", create_booking)
    router.add("GET", "/bookings", lambda r: Response(200, store.for_patient(int(r.query["patientId"]))))
    return router


if __name__ == "__main__":
    from wsgiref.simple_server import make_server

    with make_server("127.0.0.1", 5083, make_app("partner-api.db")) as server:
        server.serve_forever()
