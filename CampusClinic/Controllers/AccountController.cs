using CampusClinic.Mvc.Models;
using CampusClinic.Mvc.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CampusClinic.Mvc.Controllers;

public sealed class AccountController(ClinicApiClient api) : Controller
{
    [HttpGet] public IActionResult Login(string? returnUrl = null) { ViewBag.ReturnUrl = returnUrl; return View(new LoginViewModel()); }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);
        var result = await api.LoginAsync(model.Email, model.Password);
        if (result is null) { ModelState.AddModelError("", "Sign-in failed. Use the demo account shown on this page."); return View(model); }
        var claims = new[] { new Claim(ClaimTypes.Name, model.Email), new Claim(ClaimTypes.Email, model.Email), new Claim(ClaimTypes.Role, result.Value.Role), new Claim("api_token", result.Value.Token) };
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
        return LocalRedirect(returnUrl ?? Url.Action("Index", "Home")!);
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(); return RedirectToAction("Index", "Home"); }
    public IActionResult Denied() => View();
}
