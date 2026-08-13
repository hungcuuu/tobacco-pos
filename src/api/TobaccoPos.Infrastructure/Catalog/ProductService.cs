using Microsoft.EntityFrameworkCore;
using Npgsql;
using TobaccoPos.Application.Catalog;
using TobaccoPos.Application.Common;
using TobaccoPos.Domain.Catalog;
using TobaccoPos.Infrastructure.Persistence;

namespace TobaccoPos.Infrastructure.Catalog;

internal sealed class ProductService(AppDbContext dbContext) : IProductService
{
    public async Task<PagedResult<ProductDto>> GetAsync(ProductQuery query, CancellationToken cancellationToken)
    {
        var products = dbContext.Products.AsNoTracking();
        var search = query.Search?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            var pattern = $"%{search}%";
            products = products.Where(x => EF.Functions.ILike(x.Sku, pattern) ||
                (x.Barcode != null && EF.Functions.ILike(x.Barcode, pattern)) ||
                EF.Functions.ILike(x.Name, pattern) ||
                (x.Brand != null && EF.Functions.ILike(x.Brand, pattern)));
        }
        if (query.IsActive.HasValue) products = products.Where(x => x.IsActive == query.IsActive.Value);

        var total = await products.CountAsync(cancellationToken);
        var items = await products.OrderBy(x => x.Name).ThenBy(x => x.Sku)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .Select(x => Map(x)).ToListAsync(cancellationToken);
        return new PagedResult<ProductDto>(items, query.Page, query.PageSize, total);
    }

    public Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Products.AsNoTracking().Where(x => x.Id == id).Select(x => Map(x))
            .SingleOrDefaultAsync(cancellationToken);

    public async Task<ProductDto> CreateAsync(SaveProductRequest request, CancellationToken cancellationToken)
    {
        await EnsureUniqueAsync(request.Sku.Trim(), Normalize(request.Barcode), null, cancellationToken);
        var now = DateTime.UtcNow;
        var product = new Product(request.Sku, request.Barcode, request.Name, request.Brand,
            request.Unit, request.CostPrice, request.SellingPrice, now);
        dbContext.Products.Add(product);
        await SaveAsync(cancellationToken);
        return Map(product);
    }

    public async Task<ProductDto?> UpdateAsync(Guid id, SaveProductRequest request, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (product is null) return null;
        await EnsureUniqueAsync(request.Sku.Trim(), Normalize(request.Barcode), id, cancellationToken);
        product.Update(request.Sku, request.Barcode, request.Name, request.Brand, request.Unit,
            request.CostPrice, request.SellingPrice, DateTime.UtcNow);
        await SaveAsync(cancellationToken);
        return Map(product);
    }

    public async Task<ProductDto?> SetStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (product is null) return null;
        product.SetActive(isActive, DateTime.UtcNow);
        await SaveAsync(cancellationToken);
        return Map(product);
    }

    private async Task EnsureUniqueAsync(string sku, string? barcode, Guid? excludedId, CancellationToken token)
    {
        if (await dbContext.Products.AnyAsync(x => x.Sku == sku && x.Id != excludedId, token))
            throw new DuplicateProductValueException("sku", "A product with this SKU already exists.");
        if (barcode is not null && await dbContext.Products.AnyAsync(x => x.Barcode == barcode && x.Id != excludedId, token))
            throw new DuplicateProductValueException("barcode", "A product with this barcode already exists.");
    }

    private async Task SaveAsync(CancellationToken token)
    {
        try { await dbContext.SaveChangesAsync(token); }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        { throw new DuplicateProductValueException("product", "The SKU or barcode is already in use."); }
    }

    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private static ProductDto Map(Product x) => new(x.Id, x.Sku, x.Barcode, x.Name, x.Brand, x.Unit,
        x.CostPrice, x.SellingPrice, x.IsActive, x.CreatedAtUtc, x.UpdatedAtUtc);
}
