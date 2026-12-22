"""Part A. The first two fail until place_order uses an outbox and the relay is written."""

import pytest

from messaging.bus import FakeBroker
from ordering.service import OrderingDb, OrderService, OutboxRelay


@pytest.fixture
def db(tmp_path):
    return OrderingDb(str(tmp_path / "ordering.db"))


def test_an_order_placed_while_the_broker_is_down_still_gets_its_event(db):
    broker = FakeBroker()
    broker.is_down = True
    order_id = OrderService(db, broker).place_order("cust-1", 450)
    broker.is_down = False
    OutboxRelay(db, broker).publish_pending()
    assert [m.read()["order_id"] for m in broker.published if m.type == "OrderPlaced"] == [order_id]


def test_the_relay_publishes_each_message_once_when_nothing_fails(db):
    broker = FakeBroker()
    orders = OrderService(db, broker)
    orders.place_order("cust-1", 100)
    orders.place_order("cust-2", 200)
    relay = OutboxRelay(db, broker)
    relay.publish_pending()
    relay.publish_pending()
    assert len([m for m in broker.published if m.type == "OrderPlaced"]) == 2


def test_an_order_is_always_saved(db):
    OrderService(db, FakeBroker()).place_order("cust-1", 75)
    with db.open() as conn:
        assert conn.execute("SELECT COUNT(*) FROM Orders").fetchone()[0] == 1
