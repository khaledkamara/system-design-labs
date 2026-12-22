"""Part B. Fails until the bug in PaymentService's retry loop is fixed."""

from partner_api.payriver import Booking, ChargeResult, PaymentService


class SlowPayRiver:
    """Charges once per idempotency key, like the real one. This time it charges the card, then times out, once."""

    def __init__(self) -> None:
        self.charges: dict = {}
        self.timeouts_left = 1

    def charge(self, request):
        result = self.charges.setdefault(request.idempotency_key, ChargeResult(f"ch_{len(self.charges) + 1}"))
        if self.timeouts_left > 0:
            self.timeouts_left -= 1
            raise TimeoutError()
        return result


def test_a_timeout_after_the_charge_does_not_charge_the_patient_twice():
    pay_river = SlowPayRiver()
    result = PaymentService(pay_river, sleep=lambda s: None).charge_for(Booking(42, 350.0))
    assert result is not None
    assert len(pay_river.charges) == 1
