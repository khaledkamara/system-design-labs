using ClinicHub.Messaging;
using Microsoft.EntityFrameworkCore;

namespace ClinicHub.Loyalty;

public class CustomerPoints
{
    public Guid CustomerId { get; set; }
    public int Points { get; set; }
}

/// <summary>The Loyalty service's own database. Add what the inbox needs.</summary>
public class LoyaltyDb(DbContextOptions<LoyaltyDb> options) : DbContext(options)
{
    public DbSet<CustomerPoints> Points => Set<CustomerPoints>();

    protected override void OnModelCreating(ModelBuilder model) => model.Entity<CustomerPoints>().HasKey(p => p.CustomerId);

    public static LoyaltyDb Open(string path) =>
        new(new DbContextOptionsBuilder<LoyaltyDb>().UseSqlite($"Data Source={path};Pooling=False").Options);
}

/// <summary>
/// Part B: one point for every full 10 of the order total. The broker delivers at least once, so the same message
/// can arrive more than once; a repeat must add no points.
/// </summary>
public sealed class OrderPlacedHandler(LoyaltyDb db)
{
    private readonly LoyaltyDb _db = db;

    public Task HandleAsync(Message message) => throw new NotImplementedException("Lab 10.2 Part B: write the inbox handler");
}
