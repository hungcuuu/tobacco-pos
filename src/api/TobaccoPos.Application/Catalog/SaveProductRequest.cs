using TobaccoPos.Domain.Catalog;

namespace TobaccoPos.Application.Catalog;

public sealed record SaveProductRequest(
    string Sku,
    string? Barcode,
    string Name,
    string? Brand,
    ProductUnit Unit,
    decimal CostPrice,
    decimal SellingPrice);
