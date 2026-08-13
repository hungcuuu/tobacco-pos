using Microsoft.EntityFrameworkCore;
using TobaccoPos.Application.Inventory;
using TobaccoPos.Domain.Catalog;
using TobaccoPos.Domain.Inventory;
using TobaccoPos.Infrastructure.Inventory;
using TobaccoPos.Infrastructure.Persistence;

namespace TobaccoPos.UnitTests.Inventory;

public sealed class InventoryServiceTests
{
    [Fact]
    public async Task Inventory_includes_products_without_a_stock_row_as_zero()
    {
        await using var context = CreateContext();
        var product = new Product(
            "ZERO-STOCK",
            "8930000000999",
            "Zero stock product",
            "Test brand",
            ProductUnit.Pack,
            10m,
            12m,
            DateTime.UtcNow);
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var result = await new InventoryService(context).GetAsync(
            new InventoryQuery(Page: 1, PageSize: 20),
            CancellationToken.None);

        var item = Assert.Single(result.Items);
        Assert.Equal(product.Id, item.ProductId);
        Assert.Equal(0, item.QuantityOnHand);
    }

    [Fact]
    public async Task Product_inventory_returns_current_quantity_and_recent_movements()
    {
        await using var context = CreateContext();
        var product = new Product(
            "WITH-STOCK",
            null,
            "Stocked product",
            null,
            ProductUnit.Pack,
            10m,
            12m,
            DateTime.UtcNow);
        var sourceId = Guid.NewGuid();
        context.Products.Add(product);
        context.ProductStocks.Add(new ProductStock(product.Id, 20, DateTime.UtcNow));
        context.StockMovements.Add(new StockMovement(
            product.Id,
            StockMovementType.StockReceipt,
            20,
            sourceId,
            DateTime.UtcNow));
        await context.SaveChangesAsync();

        var result = await new InventoryService(context).GetProductAsync(product.Id, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(20, result.QuantityOnHand);
        var movement = Assert.Single(result.Movements);
        Assert.Equal(20, movement.QuantityChange);
        Assert.Equal(sourceId, movement.SourceId);
    }

    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
}
