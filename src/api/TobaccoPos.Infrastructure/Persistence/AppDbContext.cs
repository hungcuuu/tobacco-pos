using Microsoft.EntityFrameworkCore;
using TobaccoPos.Domain.Catalog;
using TobaccoPos.Domain.Inventory;

namespace TobaccoPos.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<StockReceipt> StockReceipts => Set<StockReceipt>();
    public DbSet<StockReceiptLine> StockReceiptLines => Set<StockReceiptLine>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<ProductStock> ProductStocks => Set<ProductStock>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        EnsureInventoryHistoryIsAppendOnly();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        EnsureInventoryHistoryIsAppendOnly();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void EnsureInventoryHistoryIsAppendOnly()
    {
        if (ChangeTracker.Entries<StockMovement>()
            .Any(x => x.State is EntityState.Modified or EntityState.Deleted))
            throw new InvalidOperationException("Stock movements are append-only and cannot be updated or deleted.");
        if (ChangeTracker.Entries<StockReceipt>()
            .Any(x => x.State is EntityState.Modified or EntityState.Deleted) ||
            ChangeTracker.Entries<StockReceiptLine>()
                .Any(x => x.State is EntityState.Modified or EntityState.Deleted))
            throw new InvalidOperationException("Posted stock receipts are append-only and cannot be updated or deleted.");
    }
}
