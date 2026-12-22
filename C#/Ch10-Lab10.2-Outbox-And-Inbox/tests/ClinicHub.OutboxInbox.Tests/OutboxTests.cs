using ClinicHub.Messaging;
using ClinicHub.Ordering;

namespace ClinicHub.OutboxInbox.Tests;

/// <summary>Part A. The first two fail until PlaceOrder uses an outbox and the relay is written.</summary>
public sealed class OutboxTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"ordering-{Guid.NewGuid():N}.db");
    private readonly FakeBroker _broker = new();

    public OutboxTests()
    {
        using var db = OrderingDb.Open(_path);
        db.Database.EnsureCreated();
    }

    public void Dispose() { try { File.Delete(_path); } catch (IOException) { } }

    [Fact]
    public async Task An_order_placed_while_the_broker_is_down_still_gets_its_event()
    {
        _broker.IsDown = true;
        Guid orderId;
        await using (var db = OrderingDb.Open(_path))
            orderId = await new OrderService(db, _broker).PlaceOrder(new PlaceOrder(Guid.NewGuid(), 450m));

        _broker.IsDown = false;
        await using (var db = OrderingDb.Open(_path))
            await new OutboxRelay(db, _broker).PublishPendingAsync();

        Assert.Single(_broker.Published, m => m.Type == nameof(OrderPlaced) && m.Read<OrderPlaced>().OrderId == orderId);
    }

    [Fact]
    public async Task The_relay_publishes_each_message_once_when_nothing_fails()
    {
        await using (var db = OrderingDb.Open(_path))
        {
            var orders = new OrderService(db, _broker);
            await orders.PlaceOrder(new PlaceOrder(Guid.NewGuid(), 100m));
            await orders.PlaceOrder(new PlaceOrder(Guid.NewGuid(), 200m));
        }

        await using (var db = OrderingDb.Open(_path))
        {
            var relay = new OutboxRelay(db, _broker);
            await relay.PublishPendingAsync();
            await relay.PublishPendingAsync();
        }

        Assert.Equal(2, _broker.Published.Count(m => m.Type == nameof(OrderPlaced)));
    }

    [Fact]
    public async Task An_order_is_always_saved()
    {
        await using (var db = OrderingDb.Open(_path))
            await new OrderService(db, _broker).PlaceOrder(new PlaceOrder(Guid.NewGuid(), 75m));

        await using var check = OrderingDb.Open(_path);
        Assert.Equal(1, check.Orders.Count());
    }
}
