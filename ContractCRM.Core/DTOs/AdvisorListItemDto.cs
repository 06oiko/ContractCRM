namespace ContractCRM.Core.DTOs;

public sealed class AdvisorListItemDto
{
    public int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Email { get; init; }
    public required string Phone { get; init; }
    public required string PersonalNumber { get; init; }
    public int Age { get; init; }
}
