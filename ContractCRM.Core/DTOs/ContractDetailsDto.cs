namespace ContractCRM.Core.DTOs;

public sealed class ContractDetailsDto
{
    public int Id { get; init; }
    public required string RegistrationNumber { get; init; }
    public int InstitutionId { get; init; }
    public required string InstitutionName { get; init; }
    public int ClientId { get; init; }
    public required string ClientFullName { get; init; }
    public int ManagerAdvisorId { get; init; }
    public DateOnly ConclusionDate { get; init; }
    public DateOnly ValidFrom { get; init; }
    public DateOnly? TerminationDate { get; init; }
    public IReadOnlyList<ContractAdvisorItemDto> Advisors { get; init; } = [];
}
