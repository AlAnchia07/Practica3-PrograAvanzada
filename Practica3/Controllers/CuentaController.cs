using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Practica3.Models;

namespace Practica3.Controllers;

[AllowAnonymous]
public class CuentaController : Controller
{
    private readonly AuthenticationCredentials _credentials;
    private readonly IPasswordHasher<string> _passwordHasher;

    public CuentaController(
        AuthenticationCredentials credentials,
        IPasswordHasher<string> passwordHasher)
    {
        _credentials = credentials;
        _passwordHasher = passwordHasher;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(model);

        if (string.IsNullOrWhiteSpace(_credentials.UserName) ||
            string.IsNullOrWhiteSpace(_credentials.PasswordHash))
        {
            ModelState.AddModelError(string.Empty,
                "El acceso no está configurado. Configure TechRepairAuth__Username y TechRepairAuth__Password.");
            return View(model);
        }

        var correctUser = string.Equals(
            model.UserName,
            _credentials.UserName,
            StringComparison.OrdinalIgnoreCase);

        var passwordCheck = _passwordHasher.VerifyHashedPassword(
            _credentials.UserName,
            _credentials.PasswordHash,
            model.Password);

        if (!correctUser || passwordCheck == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Usuario o contraseña incorrectos.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, _credentials.UserName),
            new(ClaimTypes.Name, _credentials.UserName),
            new("permission", "manage")
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = model.RememberMe,
            AllowRefresh = true
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProperties);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }
}
