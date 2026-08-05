using DkAssist.Domain.Authorization;
using DkAssist.Infrastructure.Data;
using DkAssist.Presentation.Configuration;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace DkAssist.Presentation.Services;

public sealed class IdentityBootstrapService(
    DkAssistDbContext dbContext,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IOptions<IdentityBootstrapOptions> options,
    ILogger<IdentityBootstrapService> logger)
{
    private const int LegacyBusinessId = 1;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var bootstrap = options.Value;
        if (!bootstrap.Enabled) return;
        if (string.IsNullOrWhiteSpace(bootstrap.Email) || string.IsNullOrWhiteSpace(bootstrap.Password))
        {
            logger.LogWarning("Identity bootstrap was enabled without valid required values.");
            return;
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var legacyBusiness = await dbContext.Negocios.SingleOrDefaultAsync(n => n.Id == LegacyBusinessId, cancellationToken);
        if (legacyBusiness is null)
        {
            logger.LogWarning("Identity bootstrap could not find the legacy business.");
            return;
        }

        if (!await roleManager.RoleExistsAsync(DkRoles.Administrador))
        {
            var roleResult = await roleManager.CreateAsync(new IdentityRole(DkRoles.Administrador));
            if (!roleResult.Succeeded) throw new InvalidOperationException("Identity bootstrap could not create the administrator role.");
        }

        var user = await userManager.FindByEmailAsync(bootstrap.Email);
        if (user is null)
        {
            user = new ApplicationUser { UserName = bootstrap.Email, Email = bootstrap.Email, NegocioId = LegacyBusinessId };
            var createResult = await userManager.CreateAsync(user, bootstrap.Password);
            if (!createResult.Succeeded) throw new InvalidOperationException("Identity bootstrap could not create the administrator account.");
        }
        else if (user.NegocioId != LegacyBusinessId)
        {
            logger.LogWarning("Identity bootstrap account belongs to a different business.");
            return;
        }

        if (!await userManager.IsInRoleAsync(user, DkRoles.Administrador))
        {
            var roleResult = await userManager.AddToRoleAsync(user, DkRoles.Administrador);
            if (!roleResult.Succeeded) throw new InvalidOperationException("Identity bootstrap could not assign the administrator role.");
        }

        await transaction.CommitAsync(cancellationToken);
        logger.LogInformation("Identity bootstrap completed.");
    }
}
