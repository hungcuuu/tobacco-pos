using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TobaccoPos.Domain.Catalog;
using TobaccoPos.Domain.Inventory;

namespace TobaccoPos.Infrastructure.Persistence.Configurations;

internal sealed class ProductStockConfiguration : IEntityTypeConfiguration<ProductStock>
{
    public void Configure(EntityTypeBuilder<ProductStock> builder)
    {
        builder.ToTable("product_stock", table =>
            table.HasCheckConstraint("CK_product_stock_QuantityOnHand", "\"QuantityOnHand\" >= 0"));
        builder.HasKey(x => x.ProductId);
        builder.Property(x => x.ProductId).ValueGeneratedNever();
        builder.Property(x => x.UpdatedAtUtc).HasColumnType("timestamp with time zone");
        builder.HasOne<Product>().WithOne().HasForeignKey<ProductStock>(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
