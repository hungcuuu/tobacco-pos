using TobaccoPos.Application.Inventory;

namespace TobaccoPos.UnitTests.Inventory;

public sealed class StockReceiptValidatorTests
{
    private readonly CreateStockReceiptRequestValidator _validator = new();

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validator_rejects_non_positive_quantity(int quantity)
    {
        var result = _validator.Validate(Request(new CreateStockReceiptLineRequest(Guid.NewGuid(), quantity, 0m)));

        Assert.Contains(result.Errors, x => x.PropertyName.EndsWith(nameof(CreateStockReceiptLineRequest.Quantity)));
    }

    [Fact]
    public void Validator_rejects_negative_unit_cost()
    {
        var result = _validator.Validate(Request(new CreateStockReceiptLineRequest(Guid.NewGuid(), 1, -1m)));

        Assert.Contains(result.Errors, x => x.PropertyName.EndsWith(nameof(CreateStockReceiptLineRequest.UnitCost)));
    }

    [Fact]
    public void Validator_rejects_duplicate_products()
    {
        var productId = Guid.NewGuid();
        var result = _validator.Validate(Request(
            new CreateStockReceiptLineRequest(productId, 10, 10m),
            new CreateStockReceiptLineRequest(productId, 20, 10m)));

        Assert.Contains(result.Errors, x => x.PropertyName == nameof(CreateStockReceiptRequest.Lines));
    }

    [Fact]
    public void Validator_requires_utc_received_date()
    {
        var request = Request(new CreateStockReceiptLineRequest(Guid.NewGuid(), 1, 0m)) with
        {
            ReceivedAtUtc = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified)
        };

        Assert.False(_validator.Validate(request).IsValid);
    }

    private static CreateStockReceiptRequest Request(params CreateStockReceiptLineRequest[] lines) =>
        new(DateTime.UtcNow, null, null, lines);
}
