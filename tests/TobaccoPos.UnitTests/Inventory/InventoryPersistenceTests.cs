using Microsoft.EntityFrameworkCore;
using TobaccoPos.Domain.Catalog;
using TobaccoPos.Domain.Inventory;
using TobaccoPos.Infrastructure.Persistence;

namespace TobaccoPos.UnitTests.Inventory;

public sealed class InventoryPersistenceTests
{
    [Fact]
    public void Receipt_lines_have_a_unique_receipt_product_index()
    {
        using var context = CreateContext();
        var entity = context.Model.FindEntityType(typeof(StockReceiptLine))!;
        var index = entity.GetIndexes().Single(x =>
            x.Properties.Select(property => property.Name)
                .SequenceEqual([nameof(StockReceiptLine.StockReceiptId), nameof(StockReceiptLine.ProductId)]));

        Assert.True(index.IsUnique);
    }

    [Fact]
    public void Product_stock_uses_product_as_its_unique_key()
    {
        using var context = CreateContext();
        var key = context.Model.FindEntityType(typeof(ProductStock))!.FindPrimaryKey()!;

        Assert.Equal(nameof(ProductStock.ProductId), Assert.Single(key.Properties).Name);
    }

    [Fact]
    public async Task Existing_stock_movement_cannot_be_modified()
    {
        await using var context = CreateContext();
        var product = Product();
        var movement = new StockMovement(
            product.Id,
            StockMovementType.StockReceipt,
            10,
            Guid.NewGuid(),
            DateTime.UtcNow);
        context.AddRange(product, movement);
        await context.SaveChangesAsync();
        context.Entry(movement).Property(nameof(StockMovement.QuantityChange)).CurrentValue = 20;

        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Existing_stock_movement_cannot_be_deleted()
    {
        await using var context = CreateContext();
        var product = Product();
        var movement = new StockMovement(
            product.Id,
            StockMovementType.StockReceipt,
            10,
            Guid.NewGuid(),
            DateTime.UtcNow);
        context.AddRange(product, movement);
        await context.SaveChangesAsync();
        context.StockMovements.Remove(movement);

        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());
    }

    private static Product Product() =>
        new("SKU-1", null, "Test product", null, ProductUnit.Pack, 10m, 12m, DateTime.UtcNow);

    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
}
