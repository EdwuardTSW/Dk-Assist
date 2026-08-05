using System.Security.Claims;
using DkAssist.Infrastructure.Data;
using DkAssist.Presentation.Controllers;
using DkAssist.Presentation.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace DkAssist.Tests.Presentation.Tests;

public sealed class AccountProfileTests
{
    [Fact]
    public async Task Profile_ReturnsOnlySafeCurrentAccountData()
    {
        var options = new DbContextOptionsBuilder<DkAssistDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var dbContext = new DkAssistDbContext(options);
        dbContext.Negocios.Add(new DkAssist.Domain.Models.Negocio { Id = 42, Nombre = "Taller Norte" });
        await dbContext.SaveChangesAsync();

        var user = new ApplicationUser { Id = "user-1", Email = "persona@example.test", NegocioId = 42 };
        var store = new Mock<IUserStore<ApplicationUser>>();
        var userManager = new Mock<UserManager<ApplicationUser>>(
            store.Object,
            Options.Create(new IdentityOptions()),
            Mock.Of<IPasswordHasher<ApplicationUser>>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            Mock.Of<ILookupNormalizer>(),
            new IdentityErrorDescriber(),
            Mock.Of<IServiceProvider>(),
            Mock.Of<ILogger<UserManager<ApplicationUser>>>());
        userManager.Setup(manager => manager.GetUserAsync(It.IsAny<ClaimsPrincipal>())).ReturnsAsync(user);
        userManager.Setup(manager => manager.GetRolesAsync(user)).ReturnsAsync(["Administrador"]);
        var controller = new AccountController(dbContext, userManager.Object, null!)
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, user.Id)], "Test")) } }
        };

        var result = await controller.Profile();

        var view = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<ProfileViewModel>(view.Model);
        Assert.Equal("persona@example.test", model.Email);
        Assert.Equal("Administrador", model.Role);
        Assert.Equal("Taller Norte", model.BusinessName);
        Assert.True(model.IsActive);
        Assert.DoesNotContain(typeof(ProfileViewModel).GetProperties(), property => property.Name.Contains("Id", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(typeof(ProfileViewModel).GetProperties(), property => property.Name.Contains("Password", StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(typeof(ProfileViewModel).GetProperties(), property => property.Name.Contains("Stamp", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void ProfileAndLogout_KeepAuthenticationAndAntiforgeryRequirements()
    {
        var profile = typeof(AccountController).GetMethod(nameof(AccountController.Profile))!;
        var logout = typeof(AccountController).GetMethod(nameof(AccountController.Logout))!;

        Assert.NotNull(profile.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true).SingleOrDefault());
        Assert.NotNull(logout.GetCustomAttributes(typeof(HttpPostAttribute), inherit: true).SingleOrDefault());
        Assert.NotNull(logout.GetCustomAttributes(typeof(ValidateAntiForgeryTokenAttribute), inherit: true).SingleOrDefault());
    }
}
