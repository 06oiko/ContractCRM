using ContractCRM.Infrastructure.Identity;
using ContractCRM.Models.Login;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContractCRM.Controllers;

public class AccountController : Controller
{
    private readonly ILoginService _loginService;

    public AccountController(ILoginService loginService)
    {
        _loginService = loginService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        var loginVm = new LoginVm();

        return View(loginVm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVm loginVm)
    {
        if (!ModelState.IsValid)
        {
            return View(loginVm);
        }

        var result = await _loginService.LoginAsync(loginVm.Login, loginVm.Password);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage!);
            return View(loginVm);
        }

        return RedirectToAction("Index", "Contracts");
    }

    [Authorize]
    [ValidateAntiForgeryToken]
    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _loginService.LogoutAsync();

        return RedirectToAction("Index", "Home");
    }
}
