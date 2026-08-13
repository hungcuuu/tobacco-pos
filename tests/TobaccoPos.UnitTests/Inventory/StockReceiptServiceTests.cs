using Microsoft.EntityFrameworkCore;
using TobaccoPos.Application.Inventory;
using TobaccoPos.Domain.Catalog;
using TobaccoPos.Domain.Inventory;
using TobaccoPos.Infrastructure.Inventory;
using TobaccoPos.Infrastructure.Persistence;

namespace TobaccoPos.UnitTests.Inventory;

public sealed class StockReceiptServiceTests
{
    [Fact]
    public async Task Receipt_adds_to_existing_stock_and_creates_movement()
    {
        await using var context = CreateContext();
        var product = Product();
        context.Products.Add(product);
        context.ProductStocks.Add(new ProductStock(product.Id, 10, DateTime.UtcNow));
        await context.SaveChangesAsync();

        var receipt = await Service(context).CreateAsync(
            Request(new CreateStockReceiptLineRequest(product.Id, 20, 32000m)),
            CancellationToken.None);

        Assert.Equal(30, (await context.ProductStocks.SingleAsync()).QuantityOnHand);
        var movement = await context.StockMovements.SingleAsync();
        Assert.Equal(20, movement.QuantityChange);
        Assert.Equal(StockMovementType.StockReceipt, movement.MovementType);
        Assert.Equal(receipt.Id, movement.SourceId);
    }

    [Fact]
    public async Task Receipt_creates_stock_for_a_product_without_a_balance()
    {
        await using var context = CreateContext();
        var product = Product();
        context.Products.Add(product);
        await context.SaveChangesAsync();

        await Service(context).CreateAsync(
            Request(new CreateStockReceiptLineRequest(product.Id, 20, 32000m)),
            CancellationToken.None);

        var stock = await context.ProductStocks.SingleAsync();
        Assert.Equal(product.Id, stock.ProductId);
        Assert.Equal(20, stock.QuantityOnHand);
    }

    [Fact]
    public async Task Missing_product_rejects_the_entire_receipt()
    {
        await using var context = CreateContext();
        var product = Product();
        context.Products.Add(product);
        context.ProductStocks.Add(new ProductStock(product.Id, 10, DateTime.UtcNow));
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<StockReceiptProductException>(() => Service(context).CreateAsync(
            Request(
                new CreateStockReceiptLineRequest(product.Id, 20, 32000m),
                new CreateStockReceiptLineRequest(Guid.NewGuid(), 5, 10000m)),
            CancellationToken.None));

        Assert.Empty(context.StockReceipts);
        Assert.Empty(context.StockReceiptLines);
        Assert.Empty(context.StockMovements);
        Assert.Equal(10, (await context.ProductStocks.SingleAsync()).QuantityOnHand);
    }

    [Fact]
    public async Task Inactive_product_rejects_the_entire_receipt()
    {
        await using var context = CreateContext();
        var product = Product();
        product.SetActive(false, DateTime.UtcNow);
        context.Products.Add(product);
        await context.SaveChangesAsync();

        var exception = await Assert.ThrowsAsync<StockReceiptProductException>(() => Service(context).CreateAsync(
            Request(new CreateStockReceiptLineRequest(product.Id, 20, 32000m)),
            CancellationToken.None));

        Assert.Equal(StockReceiptProductError.Inactive, exception.Error);
        Assert.Empty(context.StockReceipts);
        Assert.Empty(context.StockReceiptLines);
        Assert.Empty(context.StockMovements);
        Assert.Empty(context.ProductStocks);
    }

    [Fact]
    public async Task Duplicate_product_lines_are_rejected_without_persistence()
    {
        await using var context = CreateContext();
        var product = Product();
        context.Products.Add(product);
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<ArgumentException>(() => Service(context).CreateAsync(
            Request(
                new CreateStockReceiptLineRequest(product.Id, 10, 32000m),
                new CreateStockReceiptLineRequest(product.Id, 20, 32000m)),
            CancellationToken.None));

        Assert.Empty(context.StockReceipts);
        Assert.Empty(context.StockReceiptLines);
        Assert.Empty(context.StockMovements);
        Assert.Empty(context.ProductStocks);
    }

    [Fact]
    public async Task Multiple_receipts_accumulate_stock_and_retain_movements()
    {
        await using var context = CreateContext();
        var product = Product();
        context.Products.Add(product);
        await context.SaveChangesAsync();
        var service = Service(context);

        await service.CreateAsync(
            Request(new CreateStockReceiptLineRequest(product.Id, 20, 32000m)),
            CancellationToken.None);
        await service.CreateAsync(
            Request(new CreateStockReceiptLineRequest(product.Id, 10, 31000m)),
            CancellationToken.None);

        Assert.Equal(30, (await context.ProductStocks.SingleAsync()).QuantityOnHand);
        var movements = await context.StockMovements.OrderBy(x => x.CreatedAtUtc).ToListAsync();
        Assert.Equal(2, movements.Count);
        Assert.Equal(30, movements.Sum(x => x.QuantityChange));
        Assert.Equal(2, movements.Select(x => x.SourceId).Distinct().Count());
    }

    [Fact]
    public async Task Receipt_queries_return_posted_receipt_and_product_details()
    {
        await using var context = CreateContext();
        var product = Product();
        context.Products.Add(product);
        await context.SaveChangesAsync();
        var service = Service(context);
        var created = await service.CreateAsync(
            Request(new CreateStockReceiptLineRequest(product.Id, 20, 32000m)),
            CancellationToken.None);

        var page = await service.GetAsync(new StockReceiptQuery(), CancellationToken.None);
        var detail = await service.GetByIdAsync(created.Id, CancellationToken.None);

        Assert.Equal(1, page.TotalCount);
        Assert.Equal(20, Assert.Single(page.Items).TotalQuantity);
        var line = Assert.Single(Assert.IsType<StockReceiptDto>(detail).Lines);
        Assert.Equal(product.Sku, line.Sku);
        Assert.Equal(product.Name, line.ProductName);
        Assert.Equal(ProductUnit.Pack, line.Unit);
        Assert.Equal(32000m, line.UnitCost);
    }

    private static StockReceiptService Service(AppDbContext context) => new(context);

    private static CreateStockReceiptRequest Request(params CreateStockReceiptLineRequest[] lines) =>
        new(DateTime.UtcNow, "INV-001", "Initial stock", lines);

    private static Product Product() =>
        new($"SKU-{Guid.NewGuid():N}", null, "Test product", "Test brand", ProductUnit.Pack,
            25000m, 32000m, DateTime.UtcNow);

    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
}
