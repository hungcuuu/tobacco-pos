namespace TobaccoPos.Application.Inventory;

public enum StockReceiptProductError
{
    NotFound,
    Inactive
}

public sealed class StockReceiptProductException(
    Guid productId,
    StockReceiptProductError error,
    string message) : Exception(message)
{
    public Guid ProductId { get; } = productId;
    public StockReceiptProductError Error { get; } = error;
}
