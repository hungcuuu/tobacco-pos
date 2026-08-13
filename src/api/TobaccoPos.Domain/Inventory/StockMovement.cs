namespace TobaccoPos.Domain.Inventory;

public sealed class StockMovement
{
    private StockMovement() { }

    public StockMovement(
        Guid productId,
        StockMovementType movementType,
        int quantityChange,
        Guid sourceId,
        DateTime utcNow)
    {
        if (productId == Guid.Empty) throw new ArgumentException("Product is required.", nameof(productId));
        if (!Enum.IsDefined(movementType)) throw new ArgumentOutOfRangeException(nameof(movementType));
        if (movementType == StockMovementType.StockReceipt && quantityChange <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantityChange), "Stock receipt movements must increase stock.");
        if (sourceId == Guid.Empty) throw new ArgumentException("Source is required.", nameof(sourceId));
        if (utcNow == default || utcNow.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Created date and time must be UTC.", nameof(utcNow));

        Id = Guid.NewGuid();
        ProductId = productId;
        MovementType = movementType;
        QuantityChange = quantityChange;
        SourceId = sourceId;
        CreatedAtUtc = utcNow;
    }

    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public StockMovementType MovementType { get; private set; }
    public int QuantityChange { get; private set; }
    public Guid SourceId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
}
