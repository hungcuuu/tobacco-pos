using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TobaccoPos.Domain.Catalog;
using TobaccoPos.Domain.Inventory;

namespace TobaccoPos.Infrastructure.Persistence.Configurations;

internal sealed class StockReceiptLineConfiguration : IEntityTypeConfiguration<StockReceiptLine>
{
    public void Configure(EntityTypeBuilder<StockReceiptLine> builder)
    {
        builder.ToTable("stock_receipt_lines", table =>
        {
            table.HasCheckConstraint("CK_stock_receipt_lines_Quantity", "\"Quantity\" > 0");
            table.HasCheckConstraint("CK_stock_receipt_lines_UnitCost", "\"UnitCost\" >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.UnitCost).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.StockReceiptId, x.ProductId }).IsUnique();
        builder.HasIndex(x => x.ProductId);
        builder.HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
