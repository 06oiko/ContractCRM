namespace ContractCRM.Infrastructure.Identity;

public interface ILoginService
{
    Task<LoginResult> LoginAsync(
        string email,
        string password,
        bool rememberMe = false);

    Task LogoutAsync();
}
