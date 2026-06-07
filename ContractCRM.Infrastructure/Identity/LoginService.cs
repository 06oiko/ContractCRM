using Microsoft.AspNetCore.Identity;

namespace ContractCRM.Infrastructure.Identity;

public sealed class LoginService : ILoginService
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly SignInManager<ApplicationUser> signInManager;

    public LoginService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        this.userManager = userManager;
        this.signInManager = signInManager;
    }
    public async Task<LoginResult> LoginAsync(string email, string password, bool rememberMe = false)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return LoginResult.Failure("Invalid login or password.");
        }

        var result = await signInManager.PasswordSignInAsync(
            user,
            password,
            rememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            return LoginResult.Success();
        }

        if (result.IsLockedOut)
        {
            return LoginResult.Failure("User account is locked.");
        }

        return LoginResult.Failure("Invalid login or password.");
    }

    public Task LogoutAsync()
    {
        return signInManager.SignOutAsync();
    }
}
