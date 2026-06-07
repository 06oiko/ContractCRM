namespace ContractCRM.Core.DTOs;

public sealed class ContractAdvisorItemDto
{
    public int AdvisorId { get; init; }
    public required string AdvisorFullName { get; init; }
    public bool IsManager { get; init; }
}
