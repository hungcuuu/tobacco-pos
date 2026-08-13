namespace TobaccoPos.Domain.Inventory;

public sealed class ProductStock
{
    private ProductStock() { }

    public ProductStock(Guid productId, int quantityOnHand, DateTime utcNow)
    {
        if (productId == Guid.Empty) throw new ArgumentException("Product is required.", nameof(productId));
        if (quantityOnHand < 0) throw new ArgumentOutOfRangeException(nameof(quantityOnHand));
        if (utcNow == default || utcNow.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Updated date and time must be UTC.", nameof(utcNow));

        ProductId = productId;
        QuantityOnHand = quantityOnHand;
        UpdatedAtUtc = utcNow;
    }

    public Guid ProductId { get; private set; }
    public int QuantityOnHand { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public void Receive(int quantity, DateTime utcNow)
    {
        if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (utcNow == default || utcNow.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Updated date and time must be UTC.", nameof(utcNow));

        QuantityOnHand = checked(QuantityOnHand + quantity);
        UpdatedAtUtc = utcNow;
    }
}
