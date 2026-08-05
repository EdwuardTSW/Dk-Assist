using DkAssist.Infrastructure.Data;
using DkAssist.Presentation.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;

namespace DkAssist.Presentation.Services;

/// <summary>
/// Executes explicitly enabled database startup operations.
/// </summary>
public sealed class DatabaseInitializer(
    DkAssistDbContext dbContext,
    IOptions<DatabaseInitializationOptions> options,
    IOptions<BootstrapOptions> bootstrapOptions,
    UserManager<ApplicationUser> userManager,
    IHostEnvironment environment,
    ILogger<DatabaseInitializer> logger)
{
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var initializationOptions = options.Value;

        if (initializationOptions.ApplyMigrations)
        {
            logger.LogInformation("Applying EF Core migrations during application startup.");
            await dbContext.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);

        }

        if (!initializationOptions.SeedDemoData)
        {
            return;
        }

        if (!environment.IsDevelopment())
        {
            logger.LogWarning("Demo data seeding is disabled outside the Development environment.");
            return;
        }

        logger.LogInformation("Seeding demonstration data during application startup.");
        var bootstrap = bootstrapOptions.Value;
        await DemoDataSeeder.SeedAsync(dbContext, userManager, bootstrap.DemoBusinessName,
            bootstrap.DemoAdminEmail, bootstrap.DemoAdminPassword, cancellationToken).ConfigureAwait(false);
    }
}
