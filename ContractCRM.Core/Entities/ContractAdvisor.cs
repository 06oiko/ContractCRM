namespace ContractCRM.Core.Entities;

public sealed class ContractAdvisor
{
    public int AdvisorId { get; set; }
    public required Advisor AdvisorNavigation { get; set; }
    public int ContractId { get; set; }
    public required Contract ContractNavigation { get; set; }
    public bool IsManager { get; set; }
    public DateOnly AssignedDate { get; set; }
}
