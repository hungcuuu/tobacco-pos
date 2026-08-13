using TobaccoPos.Domain.Catalog;

namespace TobaccoPos.UnitTests.Catalog;

public sealed class ProductTests
{
    [Fact]
    public void Product_requires_sku() =>
        Assert.Throws<ArgumentException>(() => Create(sku: "  "));

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    public void Product_rejects_negative_prices(decimal cost, decimal selling) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create(costPrice: cost, sellingPrice: selling));

    [Fact]
    public void Product_can_be_deactivated()
    {
        var product = Create();
        product.SetActive(false, DateTime.UtcNow.AddMinutes(1));
        Assert.False(product.IsActive);
    }

    private static Product Create(string sku = "TEST-PACK", decimal costPrice = 10, decimal sellingPrice = 12) =>
        new(sku, "123456", "Test product", "Test brand", ProductUnit.Pack,
            costPrice, sellingPrice, DateTime.UtcNow);
}
