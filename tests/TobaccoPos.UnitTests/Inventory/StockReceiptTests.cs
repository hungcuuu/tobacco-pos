using TobaccoPos.Domain.Inventory;

namespace TobaccoPos.UnitTests.Inventory;

public sealed class StockReceiptTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Receipt_rejects_non_positive_quantity(int quantity)
    {
        var item = new StockReceiptItem(Guid.NewGuid(), quantity, 10m);

        Assert.Throws<ArgumentOutOfRangeException>(() => Create(item));
    }

    [Fact]
    public void Receipt_rejects_negative_unit_cost()
    {
        var item = new StockReceiptItem(Guid.NewGuid(), 1, -1m);

        Assert.Throws<ArgumentOutOfRangeException>(() => Create(item));
    }

    [Fact]
    public void Receipt_requires_at_least_one_line() =>
        Assert.Throws<ArgumentException>(() => Create());

    [Fact]
    public void Receipt_rejects_duplicate_products()
    {
        var productId = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() => Create(
            new StockReceiptItem(productId, 10, 10m),
            new StockReceiptItem(productId, 20, 10m)));
    }

    [Fact]
    public void Stock_receipt_movement_must_increase_stock() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new StockMovement(
            Guid.NewGuid(),
            StockMovementType.StockReceipt,
            0,
            Guid.NewGuid(),
            DateTime.UtcNow));

    private static StockReceipt Create(params StockReceiptItem[] items) =>
        new(DateTime.UtcNow, " INV-001 ", " Initial stock ", items, DateTime.UtcNow);
}
