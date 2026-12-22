"""Step 1 of the lab: describe what the old cancel action does TODAY, right or wrong, before you move it.
One example is written for you. Add three to five more, including one at the edge of the no-show window.
Tools: old.seed_booking(chain_id, start_utc, status), old.status_of(id), old.sms_texts. Nile Care is chain 1."""

from wsgi_client import call


def test_cancelling_an_unknown_booking_returns_404(old):
    assert call(old.app, "POST", "/bookings/cancel/999999").status == 404
