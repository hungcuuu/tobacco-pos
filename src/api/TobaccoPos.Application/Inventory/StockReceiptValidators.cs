using FluentValidation;
using TobaccoPos.Domain.Inventory;

namespace TobaccoPos.Application.Inventory;

public sealed class CreateStockReceiptRequestValidator : AbstractValidator<CreateStockReceiptRequest>
{
    public CreateStockReceiptRequestValidator()
    {
        RuleFor(x => x.ReceivedAtUtc)
            .NotEmpty()
            .Must(value => value.Kind == DateTimeKind.Utc)
            .WithMessage("Received date and time must be UTC.");
        RuleFor(x => x.ExternalReference).MaximumLength(StockReceipt.ExternalReferenceMaxLength);
        RuleFor(x => x.Note).MaximumLength(StockReceipt.NoteMaxLength);
        RuleFor(x => x.Lines).NotEmpty();
        RuleForEach(x => x.Lines).SetValidator(new CreateStockReceiptLineRequestValidator());
        RuleFor(x => x.Lines)
            .Must(lines => lines is null || lines.Select(x => x.ProductId).Distinct().Count() == lines.Count)
            .WithMessage("A product cannot appear more than once in a stock receipt.");
    }
}

public sealed class CreateStockReceiptLineRequestValidator : AbstractValidator<CreateStockReceiptLineRequest>
{
    public CreateStockReceiptLineRequestValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.UnitCost).GreaterThanOrEqualTo(0);
    }
}

public sealed class StockReceiptQueryValidator : AbstractValidator<StockReceiptQuery>
{
    public StockReceiptQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}
