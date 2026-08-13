using TobaccoPos.Application.Common;

namespace TobaccoPos.Application.Inventory;

public interface IInventoryService
{
    Task<PagedResult<InventoryItemDto>> GetAsync(InventoryQuery query, CancellationToken cancellationToken);
    Task<ProductInventoryDto?> GetProductAsync(Guid productId, CancellationToken cancellationToken);
}
