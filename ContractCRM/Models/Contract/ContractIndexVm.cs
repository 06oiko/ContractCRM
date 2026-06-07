namespace ContractCRM.Models.Contract;

public sealed class ContractIndexVm
{
    public IReadOnlyList<ContractTableRowVm> Contracts { get; init; } = [];

    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public int TotalCount { get; init; }
    public string? Search { get; init; }

    public int TotalPages =>
        PageSize <= 0
            ? 0
            : (int)Math.Ceiling((double)TotalCount / PageSize);

    public bool HasPreviousPage => Page > 1;
    public bool HasNextPage => Page < TotalPages;
}
