namespace TobaccoPos.Application.Inventory;

public sealed record CreateStockReceiptRequest(
    DateTime ReceivedAtUtc,
    string? ExternalReference,
    string? Note,
    IReadOnlyList<CreateStockReceiptLineRequest> Lines);

public sealed record CreateStockReceiptLineRequest(Guid ProductId, int Quantity, decimal UnitCost);

public sealed record StockReceiptQuery(int Page = 1, int PageSize = 20);
