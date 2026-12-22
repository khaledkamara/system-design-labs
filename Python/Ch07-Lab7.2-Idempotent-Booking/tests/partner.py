"""The partner call centre's software, and a network that loses replies. Not part of the lab."""

from __future__ import annotations

from wsgi_client import Result, call


class PartnerSoftware:
    """Makes one key per booking and retries on a timeout. ``lost_replies``: how many replies the network loses."""

    def __init__(self, app, lost_replies: int = 0) -> None:
        self.app, self.lost = app, lost_replies

    def book(self, body: dict, idempotency_key: str) -> Result:
        for attempt in range(1, 5):
            result = call(self.app, "POST", "/bookings", body, {"Idempotency-Key": idempotency_key})
            if self.lost > 0:            # ClinicHub handled the request, but the reply never arrives
                self.lost -= 1
                continue
            return result
        raise TimeoutError("gave up")
