using DkAssist.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DkAssist.Presentation.Configuration;

/// <summary>
/// Registers the configured relational database provider and its migrations assembly.
/// </summary>
public static class DatabaseServiceCollectionExtensions
{
    private const string SqliteProvider = "SQLite";
    private const string PostgreSqlProvider = "PostgreSQL";
    private const string PostgreSqlMigrationsAssembly = "DkAssist.Migrations.PostgreSql";

    public static IServiceCollection AddDkAssistDatabase(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var databaseOptions = configuration.GetSection(DatabaseOptions.SectionName).Get<DatabaseOptions>()
            ?? new DatabaseOptions();
        var provider = databaseOptions.Provider;
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(provider))
        {
            throw new InvalidOperationException("A database provider must be configured before the application starts.");
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("A database connection string must be configured before the application starts.");
        }

        if (provider.Equals(SqliteProvider, StringComparison.OrdinalIgnoreCase))
        {
            if (!environment.IsDevelopment())
            {
                throw new InvalidOperationException("SQLite is only supported in the Development environment.");
            }

            services.AddDbContext<DkAssistDbContext>(options =>
                options.UseSqlite(connectionString, sqlite =>
                    sqlite.MigrationsAssembly(typeof(DkAssistDbContext).Assembly.FullName)));
            return services;
        }

        if (provider.Equals(PostgreSqlProvider, StringComparison.OrdinalIgnoreCase))
        {
            services.AddDbContext<DkAssistDbContext>(options =>
                options.UseNpgsql(connectionString, postgreSql =>
                    postgreSql.MigrationsAssembly(PostgreSqlMigrationsAssembly)));
            return services;
        }

        throw new InvalidOperationException($"The configured database provider '{provider}' is not supported.");
    }
}
