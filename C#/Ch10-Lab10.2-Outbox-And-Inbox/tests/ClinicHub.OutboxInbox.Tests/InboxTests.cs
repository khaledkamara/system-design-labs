using ClinicHub.Loyalty;
using ClinicHub.Messaging;

namespace ClinicHub.OutboxInbox.Tests;

/// <summary>Part B. These fail until the handler is written.</summary>
public sealed class InboxTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"loyalty-{Guid.NewGuid():N}.db");

    public InboxTests()
    {
        using var db = LoyaltyDb.Open(_path);
        db.Database.EnsureCreated();
    }

    public void Dispose() { try { File.Delete(_path); } catch (IOException) { } }

    private async Task Deliver(Message message)
    {
        await using var db = LoyaltyDb.Open(_path);
        await new OrderPlacedHandler(db).HandleAsync(message);
    }

    private int PointsOf(Guid customer)
    {
        using var db = LoyaltyDb.Open(_path);
        return db.Points.Where(p => p.CustomerId == customer).Select(p => p.Points).SingleOrDefault();
    }

    [Fact]
    public async Task An_order_adds_one_point_per_full_ten()
    {
        var customer = Guid.NewGuid();
        await Deliver(Message.For(Guid.NewGuid(), new OrderPlaced(Guid.NewGuid(), customer, 455m)));
        Assert.Equal(45, PointsOf(customer));
    }

    [Fact]
    public async Task The_same_message_delivered_twice_adds_points_once()
    {
        var customer = Guid.NewGuid();
        var message = Message.For(Guid.NewGuid(), new OrderPlaced(Guid.NewGuid(), customer, 300m));

        await Deliver(message);
        await Deliver(message);

        Assert.Equal(30, PointsOf(customer));
    }

    [Fact]
    public async Task Two_orders_add_up()
    {
        var customer = Guid.NewGuid();
        await Deliver(Message.For(Guid.NewGuid(), new OrderPlaced(Guid.NewGuid(), customer, 100m)));
        await Deliver(Message.For(Guid.NewGuid(), new OrderPlaced(Guid.NewGuid(), customer, 250m)));
        Assert.Equal(35, PointsOf(customer));
    }
}
