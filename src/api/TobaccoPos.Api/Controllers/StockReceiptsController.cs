using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TobaccoPos.Application.Common;
using TobaccoPos.Application.Inventory;

namespace TobaccoPos.Api.Controllers;

[ApiController]
[Route("api/stock-receipts")]
public sealed class StockReceiptsController(
    IStockReceiptService stockReceiptService,
    IValidator<CreateStockReceiptRequest> createValidator,
    IValidator<StockReceiptQuery> queryValidator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<StockReceiptSummaryDto>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new StockReceiptQuery(page, pageSize);
        var validation = await queryValidator.ValidateAsync(query, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));

        return Ok(await stockReceiptService.GetAsync(query, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StockReceiptDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var receipt = await stockReceiptService.GetByIdAsync(id, cancellationToken);
        return receipt is null ? NotFound() : Ok(receipt);
    }

    [HttpPost]
    public async Task<ActionResult<StockReceiptDto>> Create(
        CreateStockReceiptRequest request,
        CancellationToken cancellationToken)
    {
        var validation = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));

        try
        {
            var receipt = await stockReceiptService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = receipt.Id }, receipt);
        }
        catch (StockReceiptProductException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status400BadRequest,
                title: "Stock receipt product is invalid",
                detail: exception.Message,
                extensions: new Dictionary<string, object?>
                {
                    ["productId"] = exception.ProductId,
                    ["reason"] = exception.Error.ToString()
                });
        }
    }
}
