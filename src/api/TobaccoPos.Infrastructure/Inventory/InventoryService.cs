using Microsoft.EntityFrameworkCore;
using TobaccoPos.Application.Common;
using TobaccoPos.Application.Inventory;
using TobaccoPos.Domain.Catalog;
using TobaccoPos.Infrastructure.Persistence;

namespace TobaccoPos.Infrastructure.Inventory;

internal sealed class InventoryService(AppDbContext dbContext) : IInventoryService
{
    private const int RecentMovementLimit = 50;

    public async Task<PagedResult<InventoryItemDto>> GetAsync(
        InventoryQuery query,
        CancellationToken cancellationToken)
    {
        var products = dbContext.Products.AsNoTracking();
        var search = query.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            var pattern = $"%{search}%";
            products = products.Where(x =>
                EF.Functions.ILike(x.Sku, pattern) ||
                (x.Barcode != null && EF.Functions.ILike(x.Barcode, pattern)) ||
                EF.Functions.ILike(x.Name, pattern) ||
                (x.Brand != null && EF.Functions.ILike(x.Brand, pattern)));
        }

        var totalCount = await products.CountAsync(cancellationToken);
        var items = await (
                from product in products
                join stock in dbContext.ProductStocks.AsNoTracking()
                    on product.Id equals stock.ProductId into stocks
                from stock in stocks.DefaultIfEmpty()
                orderby product.Name, product.Sku
                select new InventoryItemDto(
                    product.Id,
                    product.Sku,
                    product.Barcode,
                    product.Name,
                    product.Unit,
                    stock == null ? 0 : stock.QuantityOnHand))
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<InventoryItemDto>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<ProductInventoryDto?> GetProductAsync(
        Guid productId,
        CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.AsNoTracking()
            .Where(x => x.Id == productId)
            .Select(x => new ProductInventoryProjection(
                x.Id,
                x.Sku,
                x.Barcode,
                x.Name,
                x.Unit,
                dbContext.ProductStocks
                    .Where(stock => stock.ProductId == x.Id)
                    .Select(stock => (int?)stock.QuantityOnHand)
                    .SingleOrDefault() ?? 0))
            .SingleOrDefaultAsync(cancellationToken);

        if (product is null) return null;

        var movements = await dbContext.StockMovements.AsNoTracking()
            .Where(x => x.ProductId == productId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.Id)
            .Take(RecentMovementLimit)
            .Select(x => new StockMovementDto(
                x.MovementType,
                x.QuantityChange,
                x.SourceId,
                x.CreatedAtUtc))
            .ToListAsync(cancellationToken);

        return new ProductInventoryDto(
            product.ProductId,
            product.Sku,
            product.Barcode,
            product.Name,
            product.Unit,
            product.QuantityOnHand,
            movements);
    }

    private sealed record ProductInventoryProjection(
        Guid ProductId,
        string Sku,
        string? Barcode,
        string Name,
        ProductUnit Unit,
        int QuantityOnHand);
}
