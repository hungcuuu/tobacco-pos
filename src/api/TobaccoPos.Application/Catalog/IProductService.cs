using TobaccoPos.Application.Common;

namespace TobaccoPos.Application.Catalog;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetAsync(ProductQuery query, CancellationToken cancellationToken);
    Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ProductDto> CreateAsync(SaveProductRequest request, CancellationToken cancellationToken);
    Task<ProductDto?> UpdateAsync(Guid id, SaveProductRequest request, CancellationToken cancellationToken);
    Task<ProductDto?> SetStatusAsync(Guid id, bool isActive, CancellationToken cancellationToken);
}
