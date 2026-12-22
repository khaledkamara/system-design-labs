"""Lab 7.4, step 3. Follow decision note 22: verify the signature; check and record the event id in the same
transaction as the effect; move a payment attempt only forward; raise anything that would move it backward for
review. An event looks like {"id": "ev_101", "type": "charge.succeeded", "attemptId": "pa_1"}; the types you will
meet are charge.succeeded, charge.failed and charge.refunded."""

from __future__ import annotations

from enum import Enum

from .db import PaymentsDb


class WebhookOutcome(Enum):
    APPLIED = "applied"
    IGNORED_REPEAT = "ignored repeat"
    RAISED_FOR_REVIEW = "raised for review"
    REJECTED = "rejected"


class WebhookHandler:
    def __init__(self, db: PaymentsDb, signing_secret: str) -> None:
        self._db, self._signing_secret = db, signing_secret

    def handle(self, raw_body: str, signature_header: str) -> WebhookOutcome:
        """raw_body: the request body exactly as received (the signature covers it). Compare with hmac.compare_digest."""
        raise NotImplementedError("Lab 7.4: write the handler")
