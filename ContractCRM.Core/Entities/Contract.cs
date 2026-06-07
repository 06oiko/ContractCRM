using ContractCRM.Core.Common;

namespace ContractCRM.Core.Entities;

public sealed class Contract : SoftDeletableEntity
{
    public int Id { get; set; }
    public required string RegistrationNumber { get; set; }
    public DateOnly ConclusionDate { get; set; }
    public DateOnly ValidFrom { get; set; }
    public DateOnly? TerminationDate { get; set; }
    public int InstitutionId { get; set; }
    public required Institution InstitutionNavigation { get; set; }
    public int ClientId { get; set; }
    public required Client ClientNavigation { get; set; }
    public ICollection<ContractAdvisor> ContractAdvisors { get; set; } = [];
}
