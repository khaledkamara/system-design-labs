"""ClinicHub's booking code as Chapter 1 finds it: rules, SQL and the call to the SMS provider all live in the
handler, and the patient waits for every step. Later chapters take this apart; here it is the "before"."""

from __future__ import annotations

from datetime import datetime, timedelta, timezone

from . import db
from .sms import SmsProvider
from .tracing import HopTimer
from .web import Request, Response

NILE_CARE_ID = 1


class BookingsController:
    def __init__(self, db_path: str, sms: SmsProvider) -> None:
        self.db_path, self.sms = db_path, sms

    def book(self, request: Request, hops: HopTimer) -> Response:
        body = request.body or {}
        conn = db.connect(self.db_path)
        try:
            with hops.hop("db: read session"):
                session = conn.execute("SELECT Id, ChainId, StartUtc, Capacity FROM Sessions WHERE Id = ?",
                                       (body.get("sessionId"),)).fetchone()
            if session is None:
                return Response(404, "Unknown session")
            with hops.hop("db: read patient"):
                patient = conn.execute("SELECT Id, Phone FROM Patients WHERE Id = ?", (body.get("patientId"),)).fetchone()
            if patient is None:
                return Response(400, "Unknown patient")
            with hops.hop("db: count bookings"):
                taken = conn.execute("SELECT COUNT(*) FROM Bookings WHERE SessionId = ? AND Status = 'Booked'",
                                     (session["Id"],)).fetchone()[0]
            if taken >= session["Capacity"]:
                return Response(409, "Session is full")
            with hops.hop("db: insert booking"):
                cur = conn.execute("INSERT INTO Bookings (ChainId, SessionId, PatientId, StartUtc, Status) "
                                   "VALUES (?, ?, ?, ?, 'Booked')",
                                   (session["ChainId"], session["Id"], patient["Id"], session["StartUtc"]))
                conn.commit()
            # The patient is still waiting while we talk to the SMS provider.
            start = datetime.fromisoformat(session["StartUtc"])
            with hops.hop("sms: send confirmation"):
                self.sms.send(patient["Phone"], f"Your visit on {start:%d %b %H:%M} is booked")
            return Response(200, {"id": cur.lastrowid, "status": "Booked"})
        finally:
            conn.close()

    def cancel(self, request: Request, hops: HopTimer) -> Response:
        booking_id = int(request.params["id"])
        conn = db.connect(self.db_path)
        try:
            with hops.hop("db: read booking"):
                b = conn.execute("SELECT * FROM Bookings WHERE Id = ?", (booking_id,)).fetchone()
            if b is None:
                return Response(404)
            if b["Status"] == "Cancelled":
                return Response(400, "Already cancelled")
            no_show_hours = 4 if b["ChainId"] == NILE_CARE_ID else 2
            start = datetime.fromisoformat(b["StartUtc"])
            status = "NoShow" if datetime.now(timezone.utc) > start - timedelta(hours=no_show_hours) else "Cancelled"
            with hops.hop("db: update booking"):
                conn.execute("UPDATE Bookings SET Status = ? WHERE Id = ?", (status, booking_id))
                conn.commit()
            phone = conn.execute("SELECT Phone FROM Patients WHERE Id = ?", (b["PatientId"],)).fetchone()[0]
            with hops.hop("sms: send cancellation"):
                self.sms.send(phone, f"Your visit on {start:%d %b %H:%M} is cancelled")
            return Response(200, {"status": status})
        finally:
            conn.close()

    def list(self, request: Request, hops: HopTimer) -> Response:
        conn = db.connect(self.db_path)
        try:
            with hops.hop("db: list bookings"):
                rows = conn.execute("SELECT * FROM Bookings WHERE PatientId = ? ORDER BY StartUtc",
                                    (request.query.get("patientId"),)).fetchall()
            return Response(200, [dict(r) for r in rows])
        finally:
            conn.close()
