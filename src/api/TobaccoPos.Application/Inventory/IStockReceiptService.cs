using TobaccoPos.Application.Common;

namespace TobaccoPos.Application.Inventory;

public interface IStockReceiptService
{
    Task<StockReceiptDto> CreateAsync(CreateStockReceiptRequest request, CancellationToken cancellationToken);
    Task<PagedResult<StockReceiptSummaryDto>> GetAsync(StockReceiptQuery query, CancellationToken cancellationToken);
    Task<StockReceiptDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
