"""Part A. An amount of money in one currency. Rules: never negative; adding money in another currency is refused;
two instances with the same amount and currency are equal. About 20 lines when done.
Raise ValueError for a bad value and CurrencyMismatch for a mixed-currency sum."""

from __future__ import annotations

from decimal import Decimal


class CurrencyMismatch(Exception):
    pass


class Money:
    def __init__(self, amount: Decimal | int | str, currency: str) -> None:
        raise NotImplementedError("Lab 5.4 Part A")

    def __add__(self, other: Money) -> Money:
        raise NotImplementedError("Lab 5.4 Part A")
