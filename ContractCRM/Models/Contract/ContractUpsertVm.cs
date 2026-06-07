using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ContractCRM.Models.Contract;

public sealed class ContractUpsertVm
{
    public int? Id { get; set; }
    [Required]
    [StringLength(50)]
    public string RegistrationNumber { get; set; } = string.Empty;
    [Required]
    [Range(1, int.MaxValue)]
    public int InstitutionId { get; set; }
    [Required]
    [Range(1, int.MaxValue)]
    public int ClientId { get; set; }
    public List<int> AdvisorIds { get; set; } = [];
    [Required]
    [Range(1, int.MaxValue)]
    public int ManagerAdvisorId { get; set; }
    public int? AdvisorIdToAdd { get; set; }
    [Required]
    public DateOnly ConclusionDate { get; set; }
    [Required]
    public DateOnly ValidFrom { get; set; }
    public DateOnly? TerminationDate { get; set; }

    public IReadOnlyList<SelectListItem> InstitutionOptions { get; set; } = [];
    public IReadOnlyList<SelectListItem> ClientOptions { get; set; } = [];
    public IReadOnlyList<SelectListItem> AdvisorOptions { get; set; } = [];
}
