namespace ContractCRM.Models.Client;

using ContractCRM.Models.Contract;

public sealed class ClientDetailsVm
{
    public int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public required string Phone { get; init; }
    public required string PersonalNumber { get; init; }
    public DateOnly BirthDate { get; init; }
    public int Age { get; init; }
    public IReadOnlyList<ContractTableRowVm> Contracts { get; init; } = [];
}
