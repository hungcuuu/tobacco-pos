using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TobaccoPos.Application.Common;
using TobaccoPos.Application.Inventory;

namespace TobaccoPos.Api.Controllers;

[ApiController]
[Route("api/inventory")]
public sealed class InventoryController(
    IInventoryService inventoryService,
    IValidator<InventoryQuery> queryValidator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<InventoryItemDto>>> Get(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var query = new InventoryQuery(search, page, pageSize);
        var validation = await queryValidator.ValidateAsync(query, cancellationToken);
        if (!validation.IsValid)
            return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));

        return Ok(await inventoryService.GetAsync(query, cancellationToken));
    }

    [HttpGet("products/{productId:guid}")]
    public async Task<ActionResult<ProductInventoryDto>> GetProduct(
        Guid productId,
        CancellationToken cancellationToken)
    {
        var product = await inventoryService.GetProductAsync(productId, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }
}
