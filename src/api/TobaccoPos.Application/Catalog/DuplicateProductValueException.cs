namespace TobaccoPos.Application.Catalog;

public sealed class DuplicateProductValueException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}
