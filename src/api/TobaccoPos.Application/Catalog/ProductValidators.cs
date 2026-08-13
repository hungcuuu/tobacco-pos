using FluentValidation;
using TobaccoPos.Domain.Catalog;

namespace TobaccoPos.Application.Catalog;

public sealed class SaveProductRequestValidator : AbstractValidator<SaveProductRequest>
{
    public SaveProductRequestValidator()
    {
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(Product.SkuMaxLength);
        RuleFor(x => x.Barcode).MaximumLength(Product.BarcodeMaxLength);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(Product.NameMaxLength);
        RuleFor(x => x.Brand).MaximumLength(Product.BrandMaxLength);
        RuleFor(x => x.Unit).IsInEnum();
        RuleFor(x => x.CostPrice).GreaterThanOrEqualTo(0);
        RuleFor(x => x.SellingPrice).GreaterThanOrEqualTo(0);
    }
}

public sealed class ProductQueryValidator : AbstractValidator<ProductQuery>
{
    public ProductQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
