using ContractCRM.Core.Common;

namespace ContractCRM.Core.Entities;

public sealed class Advisor : SoftDeletableEntity
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public required string Phone { get; set; }

    // The personal number id Rodne Cislo
    public required string PersonalNumber { get; set; }
    public DateOnly BirthDate { get; set; }
    public string FullName => $"{FirstName} {LastName}";
    public ICollection<ContractAdvisor> ContractAdvisors { get; set; } = [];

    public int CalculateAge(DateOnly currentDate)
    {
        var age = currentDate.Year - BirthDate.Year;

        if (BirthDate > currentDate.AddYears(-age))
        {
            age--;
        }

        return age;
    }
}
