using DkAssist.Domain.Models;
using DkAssist.Domain.Authorization;
using DkAssist.Infrastructure.Data;
using DkAssist.Presentation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DkAssist.Presentation.Controllers;

public sealed class AccountController(
    DkAssistDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : Controller
{
    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await userManager.FindByEmailAsync(model.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, model.Password))
        {
            ModelState.AddModelError(string.Empty, "El correo o la contraseña son incorrectos.");
            return View(model);
        }

        await signInManager.SignInAsync(user, model.RememberMe);
        return LocalRedirect(Url.IsLocalUrl(model.ReturnUrl) ? model.ReturnUrl : "/");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        var negocio = new Negocio { Nombre = model.NombreNegocio };
        dbContext.Negocios.Add(negocio);
        await dbContext.SaveChangesAsync();

        var user = new ApplicationUser { UserName = model.Email, Email = model.Email, NegocioId = negocio.Id };
        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        result = await userManager.AddToRoleAsync(user, DkRoles.Administrador);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            foreach (var error in result.Errors) ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        await transaction.CommitAsync();
        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost, Authorize, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet, Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        var businessName = await dbContext.Negocios
            .Where(n => n.Id == user.NegocioId)
            .Select(n => n.Nombre)
            .SingleOrDefaultAsync();
        var roles = await userManager.GetRolesAsync(user);

        return View(new ProfileViewModel
        {
            Email = user.Email ?? user.UserName ?? string.Empty,
            Role = roles.FirstOrDefault() ?? "Sin rol asignado",
            BusinessName = businessName ?? "Negocio no disponible",
            IsActive = !user.LockoutEnd.HasValue || user.LockoutEnd <= DateTimeOffset.UtcNow
        });
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();
}
