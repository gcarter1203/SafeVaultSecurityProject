using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SecurityFinalProject.Models;
using SecurityFinalProject.Services;
using System.Security.Claims;
using SafeVaultAuthService = SecurityFinalProject.Services.AuthenticationService;

namespace SecurityFinalProject.Controllers;

public class AccountController : Controller
{
    private readonly SafeVaultAuthService _auth;

    public AccountController(SafeVaultAuthService auth)
    {
        _auth = auth;
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginModel());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _auth.AuthenticateAsync(
            model.Username,
            model.Password
        );

        if (user == null)
        {
            ModelState.AddModelError(
                "",
                "Invalid username or password."
            );

            return View(model);
        }

        var claims = new List<Claim>
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                user.UserId.ToString()
            ),
            new Claim(
                ClaimTypes.Name,
                user.Username
            ),
            new Claim(
                ClaimTypes.Role,
                user.Role
            )
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal
        );

        if (user.Role == "Admin")
        {
            return RedirectToAction("Dashboard", "Admin");
        }

        return RedirectToAction("UserHome", "Account");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        return RedirectToAction("Login");
    }

    [AllowAnonymous]
    public IActionResult Denied()
    {
        return Content("Access denied.");
    }

    [Authorize(Roles = "User")]
    [HttpGet]
    public IActionResult UserHome()
    {
        return View();
    }
}