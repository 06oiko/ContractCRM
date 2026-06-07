using System.ComponentModel.DataAnnotations;
using ContractCRM.Core.Constants;

namespace ContractCRM.Models.Advisor;

public sealed class AdvisorUpsertVm : IValidatableObject
{
    private static readonly DateOnly MinBirthDate =
        new(PersonConstraints.BirthYearMin, 1, 1);

    public int? Id { get; set; }

    [Required]
    [StringLength(PersonConstraints.FirstNameMaxLength)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(PersonConstraints.LastNameMaxLength)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(PersonConstraints.EmailMaxLength)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(PersonConstraints.PhoneMaxLength)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [StringLength(PersonConstraints.PersonalNumberMaxLength)]
    public string PersonalNumber { get; set; } = string.Empty;

    [Required]
    public DateOnly BirthDate { get; set; } =
        new(PersonConstraints.BirthYearDefault, 1, 1);

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var maxBirthDate = DateOnly.FromDateTime(DateTime.Today);

        if (BirthDate < MinBirthDate || BirthDate > maxBirthDate)
        {
            yield return new ValidationResult(
                $"Datum narození musí být mezi {MinBirthDate:dd.MM.yyyy} a {maxBirthDate:dd.MM.yyyy}.",
                [nameof(BirthDate)]);
        }
    }
}
