namespace TobaccoPos.Domain.Catalog;

public sealed class Product
{
    public const int SkuMaxLength = 64;
    public const int BarcodeMaxLength = 64;
    public const int NameMaxLength = 200;
    public const int BrandMaxLength = 100;

    private Product() { }

    public Product(string sku, string? barcode, string name, string? brand, ProductUnit unit,
        decimal costPrice, decimal sellingPrice, DateTime utcNow)
    {
        Id = Guid.NewGuid();
        SetDetails(sku, barcode, name, brand, unit, costPrice, sellingPrice, utcNow);
        IsActive = true;
        CreatedAtUtc = utcNow;
    }

    public Guid Id { get; private set; }
    public string Sku { get; private set; } = string.Empty;
    public string? Barcode { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Brand { get; private set; }
    public ProductUnit Unit { get; private set; }
    public decimal CostPrice { get; private set; }
    public decimal SellingPrice { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }

    public void Update(string sku, string? barcode, string name, string? brand, ProductUnit unit,
        decimal costPrice, decimal sellingPrice, DateTime utcNow) =>
        SetDetails(sku, barcode, name, brand, unit, costPrice, sellingPrice, utcNow);

    public void SetActive(bool isActive, DateTime utcNow)
    {
        IsActive = isActive;
        UpdatedAtUtc = utcNow;
    }

    private void SetDetails(string sku, string? barcode, string name, string? brand,
        ProductUnit unit, decimal costPrice, decimal sellingPrice, DateTime utcNow)
    {
        Sku = Require(sku, nameof(sku), SkuMaxLength);
        Barcode = Optional(barcode, nameof(barcode), BarcodeMaxLength);
        Name = Require(name, nameof(name), NameMaxLength);
        Brand = Optional(brand, nameof(brand), BrandMaxLength);
        if (!Enum.IsDefined(unit)) throw new ArgumentOutOfRangeException(nameof(unit));
        if (costPrice < 0) throw new ArgumentOutOfRangeException(nameof(costPrice));
        if (sellingPrice < 0) throw new ArgumentOutOfRangeException(nameof(sellingPrice));
        Unit = unit;
        CostPrice = costPrice;
        SellingPrice = sellingPrice;
        UpdatedAtUtc = utcNow;
    }

    private static string Require(string value, string parameter, int maxLength)
    {
        var trimmed = value?.Trim() ?? string.Empty;
        if (trimmed.Length == 0) throw new ArgumentException("Value is required.", parameter);
        if (trimmed.Length > maxLength) throw new ArgumentException($"Value cannot exceed {maxLength} characters.", parameter);
        return trimmed;
    }

    private static string? Optional(string? value, string parameter, int maxLength)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed)) return null;
        if (trimmed.Length > maxLength) throw new ArgumentException($"Value cannot exceed {maxLength} characters.", parameter);
        return trimmed;
    }
}
