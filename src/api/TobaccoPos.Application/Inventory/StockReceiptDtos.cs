using TobaccoPos.Domain.Catalog;

namespace TobaccoPos.Application.Inventory;

public sealed record StockReceiptSummaryDto(
    Guid Id,
    DateTime ReceivedAtUtc,
    string? ExternalReference,
    string? Note,
    DateTime CreatedAtUtc,
    int LineCount,
    int TotalQuantity);

public sealed record StockReceiptDto(
    Guid Id,
    DateTime ReceivedAtUtc,
    string? ExternalReference,
    string? Note,
    DateTime CreatedAtUtc,
    IReadOnlyList<StockReceiptLineDto> Lines);

public sealed record StockReceiptLineDto(
    Guid ProductId,
    string Sku,
    string ProductName,
    ProductUnit Unit,
    int Quantity,
    decimal UnitCost);
