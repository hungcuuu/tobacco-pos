using Microsoft.EntityFrameworkCore;
using TobaccoPos.Domain.Catalog;
using TobaccoPos.Infrastructure.Persistence;

namespace TobaccoPos.UnitTests.Catalog;

public sealed class ProductPersistenceTests
{
    [Theory]
    [InlineData(nameof(Product.Sku))]
    [InlineData(nameof(Product.Barcode))]
    public void Sku_and_barcode_have_unique_database_indexes(string propertyName)
    {
        using var context = CreateContext();
        var entity = context.Model.FindEntityType(typeof(Product))!;
        var index = entity.GetIndexes().Single(x => x.Properties.Count == 1 && x.Properties[0].Name == propertyName);
        Assert.True(index.IsUnique);
    }

    [Fact]
    public async Task Deactivated_product_remains_in_database()
    {
        await using var context = CreateContext();
        var product = new Product("SKU-1", null, "Test product", null, ProductUnit.Pack, 10, 12, DateTime.UtcNow);
        context.Products.Add(product);
        await context.SaveChangesAsync();
        product.SetActive(false, DateTime.UtcNow);
        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();
        Assert.False((await context.Products.SingleAsync()).IsActive);
    }

    private static AppDbContext CreateContext() => new(new DbContextOptionsBuilder<AppDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
}
