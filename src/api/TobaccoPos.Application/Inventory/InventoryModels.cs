using TobaccoPos.Domain.Catalog;
using TobaccoPos.Domain.Inventory;

namespace TobaccoPos.Application.Inventory;

public sealed record InventoryQuery(string? Search = null, int Page = 1, int PageSize = 20);

public sealed record InventoryItemDto(
    Guid ProductId,
    string Sku,
    string? Barcode,
    string Name,
    ProductUnit Unit,
    int QuantityOnHand);

public sealed record ProductInventoryDto(
    Guid ProductId,
    string Sku,
    string? Barcode,
    string Name,
    ProductUnit Unit,
    int QuantityOnHand,
    IReadOnlyList<StockMovementDto> Movements);

public sealed record StockMovementDto(
    StockMovementType MovementType,
    int QuantityChange,
    Guid SourceId,
    DateTime CreatedAtUtc);
