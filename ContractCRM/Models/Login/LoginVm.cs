using System.ComponentModel.DataAnnotations;

namespace ContractCRM.Models.Login;

public sealed class LoginVm
{
    [Required]
    [EmailAddress]
    public string Login { get; set; } = string.Empty;
    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
