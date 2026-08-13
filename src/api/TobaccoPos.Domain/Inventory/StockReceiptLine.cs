namespace TobaccoPos.Domain.Inventory;

public sealed class StockReceiptLine
{
    private StockReceiptLine() { }

    internal StockReceiptLine(Guid stockReceiptId, Guid productId, int quantity, decimal unitCost)
    {
        if (stockReceiptId == Guid.Empty) throw new ArgumentException("Stock receipt is required.", nameof(stockReceiptId));
        if (productId == Guid.Empty) throw new ArgumentException("Product is required.", nameof(productId));
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
        if (unitCost < 0) throw new ArgumentOutOfRangeException(nameof(unitCost), "Unit cost cannot be negative.");

        Id = Guid.NewGuid();
        StockReceiptId = stockReceiptId;
        ProductId = productId;
        Quantity = quantity;
        UnitCost = unitCost;
    }

    public Guid Id { get; private set; }
    public Guid StockReceiptId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public decimal UnitCost { get; private set; }
}
