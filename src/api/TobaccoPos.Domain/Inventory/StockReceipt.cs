namespace TobaccoPos.Domain.Inventory;

public sealed class StockReceipt
{
    public const int ExternalReferenceMaxLength = 100;
    public const int NoteMaxLength = 1000;

    private readonly List<StockReceiptLine> _lines = [];

    private StockReceipt() { }

    public StockReceipt(
        DateTime receivedAtUtc,
        string? externalReference,
        string? note,
        IReadOnlyCollection<StockReceiptItem> items,
        DateTime utcNow)
    {
        EnsureUtc(receivedAtUtc, nameof(receivedAtUtc));
        EnsureUtc(utcNow, nameof(utcNow));
        if (items is null || items.Count == 0)
            throw new ArgumentException("At least one stock receipt line is required.", nameof(items));

        Id = Guid.NewGuid();
        ReceivedAtUtc = receivedAtUtc;
        ExternalReference = Optional(externalReference, nameof(externalReference), ExternalReferenceMaxLength);
        Note = Optional(note, nameof(note), NoteMaxLength);
        CreatedAtUtc = utcNow;

        var productIds = new HashSet<Guid>();
        foreach (var item in items)
        {
            if (!productIds.Add(item.ProductId))
                throw new ArgumentException("A product cannot appear more than once in a stock receipt.", nameof(items));

            _lines.Add(new StockReceiptLine(Id, item.ProductId, item.Quantity, item.UnitCost));
        }
    }

    public Guid Id { get; private set; }
    public DateTime ReceivedAtUtc { get; private set; }
    public string? ExternalReference { get; private set; }
    public string? Note { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<StockReceiptLine> Lines => _lines;

    private static string? Optional(string? value, string parameter, int maxLength)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed)) return null;
        if (trimmed.Length > maxLength)
            throw new ArgumentException($"Value cannot exceed {maxLength} characters.", parameter);
        return trimmed;
    }

    private static void EnsureUtc(DateTime value, string parameter)
    {
        if (value == default)
            throw new ArgumentException("A date and time is required.", parameter);
        if (value.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Date and time must be UTC.", parameter);
    }
}

public sealed record StockReceiptItem(Guid ProductId, int Quantity, decimal UnitCost);
