using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TobaccoPos.Domain.Inventory;

namespace TobaccoPos.Infrastructure.Persistence.Configurations;

internal sealed class StockReceiptConfiguration : IEntityTypeConfiguration<StockReceipt>
{
    public void Configure(EntityTypeBuilder<StockReceipt> builder)
    {
        builder.ToTable("stock_receipts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ReceivedAtUtc).HasColumnType("timestamp with time zone");
        builder.Property(x => x.ExternalReference).HasMaxLength(StockReceipt.ExternalReferenceMaxLength);
        builder.Property(x => x.Note).HasMaxLength(StockReceipt.NoteMaxLength);
        builder.Property(x => x.CreatedAtUtc).HasColumnType("timestamp with time zone");
        builder.HasIndex(x => x.ReceivedAtUtc);
        builder.HasMany(x => x.Lines).WithOne().HasForeignKey(x => x.StockReceiptId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
