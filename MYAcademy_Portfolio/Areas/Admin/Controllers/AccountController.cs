using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MYAcademy_Portfolio.Areas.Admin.Models;
using MYAcademy_Portfolio.Entities;

namespace MYAcademy_Portfolio.Areas.Admin.Controllers;

[Area("Admin")]
public class AccountController : Controller
{
    public readonly SignInManager<AppUser> _signIn;

    public AccountController(SignInManager<AppUser> signIn)
    {
        _signIn = signIn;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel loginVm, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(loginVm);
        }

        var result = await _signIn.PasswordSignInAsync(loginVm.Email, loginVm.Password, loginVm.RememberMe, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            return View(loginVm);
        }

        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl) : RedirectToAction("Index", "DashBoard");
    }

    public async Task<IActionResult> LogOut()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }
}
