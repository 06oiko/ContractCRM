namespace ContractCRM.Core.Paging;

public readonly record struct NormalizedPageQuery(int Page, int PageSize, string? Search);

public static class PageQueryNormalizer
{
    public const int DefaultPage = 1;
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const int MaxSearchLength = 120;

    public static NormalizedPageQuery Normalize(
        int? page,
        int? pageSize,
        string? search,
        int defaultPage = DefaultPage,
        int defaultPageSize = DefaultPageSize,
        int maxPageSize = MaxPageSize,
        int maxSearchLength = MaxSearchLength)
    {
        var normalizedPage = page.GetValueOrDefault(defaultPage);
        if (normalizedPage < 1)
        {
            normalizedPage = defaultPage;
        }

        var normalizedPageSize = pageSize.GetValueOrDefault(defaultPageSize);
        normalizedPageSize = Math.Clamp(normalizedPageSize, 1, maxPageSize);

        var normalizedSearch = NormalizeSearch(search, maxSearchLength);

        return new NormalizedPageQuery(normalizedPage, normalizedPageSize, normalizedSearch);
    }

    private static string? NormalizeSearch(string? search, int maxSearchLength)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return null;
        }

        var normalized = search.Trim();
        if (normalized.Length > maxSearchLength)
        {
            normalized = normalized[..maxSearchLength];
        }

        return normalized;
    }
}
