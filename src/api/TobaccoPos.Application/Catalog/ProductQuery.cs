namespace TobaccoPos.Application.Catalog;

public sealed record ProductQuery(
    string? Search = null,
    bool? IsActive = null,
    int Page = 1,
    int PageSize = 20);
