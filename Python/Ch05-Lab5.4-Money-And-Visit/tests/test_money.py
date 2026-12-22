"""Part A's rules. These fail until Money is written."""

from decimal import Decimal

import pytest

from clinical.money import CurrencyMismatch, Money


def test_money_is_never_negative():
    with pytest.raises(ValueError):
        Money(-1, "EGP")


def test_money_in_one_currency_adds_up():
    total = Money(150, "EGP") + Money(50, "EGP")
    assert (total.amount, total.currency) == (Decimal(200), "EGP")


def test_money_in_two_currencies_does_not_add():
    with pytest.raises(CurrencyMismatch):
        Money(10, "EGP") + Money(10, "SAR")


def test_same_amount_and_currency_are_equal():
    assert Money("99.50", "EGP") == Money("99.50", "EGP")
    assert hash(Money("99.50", "EGP")) == hash(Money("99.50", "EGP"))
    assert Money("99.50", "EGP") != Money("99.50", "SAR")
