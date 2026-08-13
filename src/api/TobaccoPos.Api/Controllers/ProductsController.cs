using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TobaccoPos.Application.Catalog;
using TobaccoPos.Application.Common;

namespace TobaccoPos.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(
    IProductService productService,
    IValidator<ProductQuery> queryValidator,
    IValidator<SaveProductRequest> saveValidator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductDto>>> Get(
        [FromQuery] string? search, [FromQuery] bool? isActive, [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var query = new ProductQuery(search, isActive, page, pageSize);
        var validation = await queryValidator.ValidateAsync(query, cancellationToken);
        if (!validation.IsValid) return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));
        return Ok(await productService.GetAsync(query, cancellationToken));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await productService.GetByIdAsync(id, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(SaveProductRequest request, CancellationToken cancellationToken)
    {
        var error = await ValidateAsync(request, cancellationToken);
        if (error is not null) return error;
        try
        {
            var product = await productService.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        catch (DuplicateProductValueException exception) { return ConflictProblem(exception); }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductDto>> Update(Guid id, SaveProductRequest request, CancellationToken cancellationToken)
    {
        var error = await ValidateAsync(request, cancellationToken);
        if (error is not null) return error;
        try
        {
            var product = await productService.UpdateAsync(id, request, cancellationToken);
            return product is null ? NotFound() : Ok(product);
        }
        catch (DuplicateProductValueException exception) { return ConflictProblem(exception); }
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ProductDto>> SetStatus(Guid id, ChangeProductStatusRequest request, CancellationToken cancellationToken)
    {
        var product = await productService.SetStatusAsync(id, request.IsActive, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    private async Task<ActionResult?> ValidateAsync(SaveProductRequest request, CancellationToken token)
    {
        var validation = await saveValidator.ValidateAsync(request, token);
        return validation.IsValid ? null : BadRequest(new ValidationProblemDetails(validation.ToDictionary()));
    }

    private ObjectResult ConflictProblem(DuplicateProductValueException exception) =>
        Problem(statusCode: StatusCodes.Status409Conflict, title: "Duplicate product value",
            detail: exception.Message, extensions: new Dictionary<string, object?> { ["field"] = exception.Field });
}
