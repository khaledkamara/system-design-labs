from decimal import ROUND_HALF_UP, Decimal


class PriceFormatter:
    """Formats prices for patients. Used by more than one module (see October's rounding bug)."""

    def format(self, amount: float) -> str:
        return f"EGP {Decimal(str(amount)).quantize(Decimal('1'), rounding=ROUND_HALF_UP)}"
