"""Part B. These fail until the handler is written."""

import uuid

import pytest

from loyalty.handler import LoyaltyDb, OrderPlacedHandler
from messaging.bus import Message, OrderPlaced


@pytest.fixture
def db(tmp_path):
    return LoyaltyDb(str(tmp_path / "loyalty.db"))


def placed(customer: str, total: float) -> Message:
    return Message.for_(OrderPlaced(str(uuid.uuid4()), customer, total))


def test_an_order_adds_one_point_per_full_ten(db):
    OrderPlacedHandler(db).handle(placed("cust-1", 455))
    assert db.points_of("cust-1") == 45


def test_the_same_message_delivered_twice_adds_points_once(db):
    message = placed("cust-2", 300)
    OrderPlacedHandler(db).handle(message)
    OrderPlacedHandler(db).handle(message)
    assert db.points_of("cust-2") == 30


def test_two_orders_add_up(db):
    OrderPlacedHandler(db).handle(placed("cust-3", 100))
    OrderPlacedHandler(db).handle(placed("cust-3", 250))
    assert db.points_of("cust-3") == 35
