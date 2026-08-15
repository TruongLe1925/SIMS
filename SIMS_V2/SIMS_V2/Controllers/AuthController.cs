using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SIMS_V2.Application.DTOs.Auth;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;

namespace SIMS_V2.Controllers;

public class AuthController(IAuthService authService, IUnitOfWork unitOfWork) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Register(CancellationToken cancellationToken)
    {
        await PopulateProgramsAsync(cancellationToken);
        return View(new RegisterRequestDto());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await PopulateProgramsAsync(cancellationToken);
            return View(request);
        }

        var result = await authService.RegisterAsync(request, cancellationToken);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await PopulateProgramsAsync(cancellationToken);
            return View(request);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        return View(new LoginRequestDto());
    }

    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequestDto request, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var result = await authService.LoginAsync(request, cancellationToken);
        if (!result.Succeeded || result.UserId is null || string.IsNullOrWhiteSpace(result.RoleName))
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(request);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, result.UserId.Value.ToString()),
            new(ClaimTypes.Name, result.Username ?? request.Username),
            new(ClaimTypes.Role, result.RoleName)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

        if (string.Equals(result.RoleName, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction("Dashboard", "AdminStudent");
        }

        if (string.Equals(result.RoleName, "Lecturer", StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToAction("Manage", "Course");
        }

        return RedirectToAction("Available", "Course");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }

    private async Task PopulateProgramsAsync(CancellationToken cancellationToken)
    {
        var programs = await unitOfWork.AcademicPrograms.GetAllAsync(cancellationToken);
        ViewBag.ProgramOptions = programs
            .Select(p => new SelectListItem(p.ProgramName, p.ProgramId.ToString()))
            .ToList();
    }
}
