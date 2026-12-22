"""Decision note 22's rules. These fail until the handler is written."""

import json

import pytest

from payments.db import AttemptState, PaymentsDb
from payments.signature import sign
from payments.webhook import WebhookHandler, WebhookOutcome

SECRET = "whsec_lab_only"


@pytest.fixture
def db(tmp_path):
    db = PaymentsDb(str(tmp_path / "payments.db"))
    db.create()
    db.add_attempt("pa_1", AttemptState.SUBMITTED)
    return db


@pytest.fixture
def deliver(db):
    handler = WebhookHandler(db, SECRET)

    def send(event_id: str, type_: str, sign_with: str = SECRET) -> WebhookOutcome:
        body = json.dumps({"id": event_id, "type": type_, "attemptId": "pa_1"})
        return handler.handle(body, sign(body, sign_with))
    return send


def test_an_event_with_a_bad_signature_changes_nothing(db, deliver):
    assert deliver("ev_1", "charge.succeeded", sign_with="not-the-secret") is WebhookOutcome.REJECTED
    assert db.state_of("pa_1") is AttemptState.SUBMITTED


def test_a_success_moves_the_attempt_forward(db, deliver):
    assert deliver("ev_1", "charge.succeeded") is WebhookOutcome.APPLIED
    assert db.state_of("pa_1") is AttemptState.SUCCEEDED


def test_the_same_event_delivered_twice_is_handled_once(db, deliver):
    deliver("ev_1", "charge.succeeded")
    assert deliver("ev_1", "charge.succeeded") is WebhookOutcome.IGNORED_REPEAT
    assert db.state_of("pa_1") is AttemptState.SUCCEEDED


def test_a_refund_after_a_success_is_applied(db, deliver):
    deliver("ev_1", "charge.succeeded")
    assert deliver("ev_2", "charge.refunded") is WebhookOutcome.APPLIED
    assert db.state_of("pa_1") is AttemptState.REFUNDED


def test_an_event_that_would_move_the_attempt_backward_is_raised_for_review(db, deliver):
    deliver("ev_1", "charge.succeeded")
    deliver("ev_2", "charge.refunded")
    assert deliver("ev_3", "charge.succeeded") is WebhookOutcome.RAISED_FOR_REVIEW
    assert db.state_of("pa_1") is AttemptState.REFUNDED
    assert db.reviews_for("pa_1") == 1
