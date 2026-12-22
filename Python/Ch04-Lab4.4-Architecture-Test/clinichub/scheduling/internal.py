from uuid import UUID

from clinichub.shared.helpers import PriceFormatter


class VisitLengthRules:
    def minutes_for(self, appointment_id: UUID) -> int:
        return 30


class BookAppointment:
    def __init__(self, prices: PriceFormatter) -> None:
        self._prices = prices

    def confirmation_text(self, price: float) -> str:
        return f"Booked. You will pay {self._prices.format(price)} at the clinic."
