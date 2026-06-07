namespace ContractCRM.Core.DTOs;

public sealed class ContractListItemDto
{
    public int Id { get; init; }
    public required string RegistrationNumber { get; init; }
    public required string InstitutionName { get; init; }
    public required string ClientFullName { get; init; }
    public required string ManagerFullName { get; init; }
    public DateOnly ConclusionDate { get; init; }
    public DateOnly ValidFrom { get; init; }
    public DateOnly? TerminationDate { get; init; }
}