using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TobaccoPos.Application.Common;
using TobaccoPos.Application.Inventory;
using TobaccoPos.Domain.Catalog;
using TobaccoPos.Domain.Inventory;
using TobaccoPos.Infrastructure.Persistence;

namespace TobaccoPos.Infrastructure.Inventory;

internal sealed class StockReceiptService(AppDbContext dbContext) : IStockReceiptService
{
    public async Task<StockReceiptDto> CreateAsync(
        CreateStockReceiptRequest request,
        CancellationToken cancellationToken)
    {
        var items = request.Lines?.Select(x => new StockReceiptItem(x.ProductId, x.Quantity, x.UnitCost)).ToArray()
            ?? throw new ArgumentException("Stock receipt lines are required.", nameof(request));
        var now = DateTime.UtcNow;
        var receipt = new StockReceipt(
            request.ReceivedAtUtc,
            request.ExternalReference,
            request.Note,
            items,
            now);

        IDbContextTransaction? transaction = null;
        try
        {
            if (dbContext.Database.IsRelational())
                transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            var productIds = receipt.Lines.Select(x => x.ProductId).ToArray();
            var products = await dbContext.Products
                .Where(x => productIds.Contains(x.Id))
                .Select(x => new ProductProjection(x.Id, x.Sku, x.Name, x.Unit, x.IsActive))
                .ToDictionaryAsync(x => x.Id, cancellationToken);

            foreach (var line in receipt.Lines)
            {
                if (!products.TryGetValue(line.ProductId, out var product))
                    throw new StockReceiptProductException(
                        line.ProductId,
                        StockReceiptProductError.NotFound,
                        $"Product '{line.ProductId}' does not exist.");
                if (!product.IsActive)
                    throw new StockReceiptProductException(
                        line.ProductId,
                        StockReceiptProductError.Inactive,
                        $"Product '{line.ProductId}' is inactive.");
            }

            dbContext.StockReceipts.Add(receipt);
            dbContext.StockMovements.AddRange(receipt.Lines.Select(line => new StockMovement(
                line.ProductId,
                StockMovementType.StockReceipt,
                line.Quantity,
                receipt.Id,
                now)));

            if (dbContext.Database.IsRelational())
            {
                await dbContext.SaveChangesAsync(cancellationToken);
                foreach (var line in receipt.Lines.OrderBy(x => x.ProductId))
                    await IncrementStockAsync(line.ProductId, line.Quantity, now, cancellationToken);
            }
            else
            {
                await UpdateTrackedStockAsync(receipt.Lines, now, cancellationToken);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            if (transaction is not null)
                await transaction.CommitAsync(cancellationToken);

            return Map(receipt, products);
        }
        catch
        {
            if (transaction is not null)
                await transaction.RollbackAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (transaction is not null)
                await transaction.DisposeAsync();
        }
    }

    public async Task<PagedResult<StockReceiptSummaryDto>> GetAsync(
        StockReceiptQuery query,
        CancellationToken cancellationToken)
    {
        var receipts = dbContext.StockReceipts.AsNoTracking();
        var totalCount = await receipts.CountAsync(cancellationToken);
        var items = await receipts
            .OrderByDescending(x => x.ReceivedAtUtc)
            .ThenByDescending(x => x.CreatedAtUtc)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(x => new StockReceiptSummaryDto(
                x.Id,
                x.ReceivedAtUtc,
                x.ExternalReference,
                x.Note,
                x.CreatedAtUtc,
                x.Lines.Count,
                x.Lines.Sum(line => line.Quantity)))
            .ToListAsync(cancellationToken);

        return new PagedResult<StockReceiptSummaryDto>(items, query.Page, query.PageSize, totalCount);
    }

    public async Task<StockReceiptDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var receipt = await dbContext.StockReceipts.AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => new ReceiptProjection(
                x.Id,
                x.ReceivedAtUtc,
                x.ExternalReference,
                x.Note,
                x.CreatedAtUtc))
            .SingleOrDefaultAsync(cancellationToken);
        if (receipt is null) return null;

        var lines = await (
                from line in dbContext.StockReceiptLines.AsNoTracking()
                join product in dbContext.Products.AsNoTracking() on line.ProductId equals product.Id
                where line.StockReceiptId == id
                orderby product.Name, product.Sku
                select new StockReceiptLineDto(
                    line.ProductId,
                    product.Sku,
                    product.Name,
                    product.Unit,
                    line.Quantity,
                    line.UnitCost))
            .ToListAsync(cancellationToken);

        return new StockReceiptDto(
            receipt.Id,
            receipt.ReceivedAtUtc,
            receipt.ExternalReference,
            receipt.Note,
            receipt.CreatedAtUtc,
            lines);
    }

    private Task IncrementStockAsync(
        Guid productId,
        int quantity,
        DateTime utcNow,
        CancellationToken cancellationToken) =>
        dbContext.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO product_stock ("ProductId", "QuantityOnHand", "UpdatedAtUtc")
            VALUES ({productId}, {quantity}, {utcNow})
            ON CONFLICT ("ProductId") DO UPDATE
            SET "QuantityOnHand" = product_stock."QuantityOnHand" + EXCLUDED."QuantityOnHand",
                "UpdatedAtUtc" = EXCLUDED."UpdatedAtUtc";
            """, cancellationToken);

    private async Task UpdateTrackedStockAsync(
        IReadOnlyCollection<StockReceiptLine> lines,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var productIds = lines.Select(x => x.ProductId).ToArray();
        var stocks = await dbContext.ProductStocks
            .Where(x => productIds.Contains(x.ProductId))
            .ToDictionaryAsync(x => x.ProductId, cancellationToken);

        foreach (var line in lines)
        {
            if (stocks.TryGetValue(line.ProductId, out var stock))
            {
                stock.Receive(line.Quantity, utcNow);
            }
            else
            {
                stock = new ProductStock(line.ProductId, line.Quantity, utcNow);
                stocks.Add(line.ProductId, stock);
                dbContext.ProductStocks.Add(stock);
            }
        }
    }

    private static StockReceiptDto Map(
        StockReceipt receipt,
        IReadOnlyDictionary<Guid, ProductProjection> products) =>
        new(
            receipt.Id,
            receipt.ReceivedAtUtc,
            receipt.ExternalReference,
            receipt.Note,
            receipt.CreatedAtUtc,
            receipt.Lines.Select(line =>
            {
                var product = products[line.ProductId];
                return new StockReceiptLineDto(
                    line.ProductId,
                    product.Sku,
                    product.Name,
                    product.Unit,
                    line.Quantity,
                    line.UnitCost);
            }).ToList());

    private sealed record ProductProjection(
        Guid Id,
        string Sku,
        string Name,
        ProductUnit Unit,
        bool IsActive);

    private sealed record ReceiptProjection(
        Guid Id,
        DateTime ReceivedAtUtc,
        string? ExternalReference,
        string? Note,
        DateTime CreatedAtUtc);
}
