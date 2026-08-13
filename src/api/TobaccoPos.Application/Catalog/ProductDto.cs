using TobaccoPos.Domain.Catalog;

namespace TobaccoPos.Application.Catalog;

public sealed record ProductDto(
    Guid Id,
    string Sku,
    string? Barcode,
    string Name,
    string? Brand,
    ProductUnit Unit,
    decimal CostPrice,
    decimal SellingPrice,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime UpdatedAtUtc);
