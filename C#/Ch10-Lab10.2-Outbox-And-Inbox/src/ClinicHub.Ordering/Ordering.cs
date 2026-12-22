using ClinicHub.Messaging;
using Microsoft.EntityFrameworkCore;

namespace ClinicHub.Ordering;

public sealed record PlaceOrder(Guid CustomerId, decimal Total);

public class Order
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public decimal Total { get; set; }
    public DateTime PlacedAt { get; set; }

    public static Order Create(PlaceOrder cmd) =>
        new() { Id = Guid.NewGuid(), CustomerId = cmd.CustomerId, Total = cmd.Total, PlacedAt = DateTime.UtcNow };
}

/// <summary>Ordering's own database. Add what the outbox needs.</summary>
public class OrderingDb(DbContextOptions<OrderingDb> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    public static OrderingDb Open(string path) =>
        new(new DbContextOptionsBuilder<OrderingDb>().UseSqlite($"Data Source={path};Pooling=False").Options);
}

/// <summary>Part A: the method as the workbook prints it. Find the problem and rewrite it with an outbox.</summary>
public sealed class OrderService(OrderingDb db, IMessageBus bus)
{
    private readonly OrderingDb _db = db;
    private readonly IMessageBus _bus = bus;

    public async Task<Guid> PlaceOrder(PlaceOrder cmd)
    {
        var order = Order.Create(cmd);
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();
        await _bus.PublishAsync(Message.For(Guid.NewGuid(), new OrderPlaced(order.Id, order.CustomerId, order.Total)));
        return order.Id;
    }
}

/// <summary>Part A, step 2: the relay that publishes what the outbox holds. Returns how many messages it published.</summary>
public sealed class OutboxRelay(OrderingDb db, IMessageBus bus)
{
    private readonly OrderingDb _db = db;
    private readonly IMessageBus _bus = bus;

    public Task<int> PublishPendingAsync() => throw new NotImplementedException("Lab 10.2 Part A: write the relay");
}
