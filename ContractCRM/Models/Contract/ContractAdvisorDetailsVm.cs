namespace ContractCRM.Models.Contract;

public sealed class ContractAdvisorDetailsVm
{
    public int AdvisorId { get; init; }
    public required string AdvisorFullName { get; init; }
    public bool IsManager { get; init; }
}
