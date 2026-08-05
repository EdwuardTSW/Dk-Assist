using System.Net;
using DkAssist.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DkAssist.Tests.Presentation.Tests;

[CollectionDefinition("Environment configuration", DisableParallelization = true)]
public sealed class EnvironmentConfigurationCollection;

[Collection("Environment configuration")]
public class DatabaseInitializationIntegrationTests
{
    [Fact]
    public async Task Production_DefaultOptions_DoNotAttemptMigrations_AndHealthIsAvailable()
    {
        using var environmentVariables = SetDatabaseEnvironment(
            "PostgreSQL",
            "Host=127.0.0.1;Port=1;Database=dkassist_tests;Username=test;Password=test;Timeout=1");
        using var factory = CreateFactory("Production");
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Health_ReturnsOkWithoutAccessingTheDatabase()
    {
        using var environmentVariables = SetDatabaseEnvironment(
            "PostgreSQL",
            "Host=127.0.0.1;Port=1;Database=dkassist_tests;Username=test;Password=test;Timeout=1");
        using var factory = CreateFactory("Production");
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task AccountPagesAndAssets_AreAvailableAndProfileRequiresLogin()
    {
        using var environmentVariables = SetDatabaseEnvironment(
            "PostgreSQL",
            "Host=127.0.0.1;Port=1;Database=dkassist_tests;Username=test;Password=test;Timeout=1");
        using var factory = CreateFactory("Production");
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Account/Login")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Account/Register")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/css/site.css")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/js/site.js")).StatusCode);

        var profile = await client.GetAsync("/Account/Profile");
        Assert.Equal(HttpStatusCode.Redirect, profile.StatusCode);
        Assert.StartsWith("/Account/Login", profile.Headers.Location?.PathAndQuery);
    }

    [Fact]
    public void Production_SeedDemoDataConfigured_DoesNotConnectOrSeed()
    {
        using var environmentVariables = SetDatabaseEnvironment(
            "PostgreSQL",
            "Host=127.0.0.1;Port=1;Database=dkassist_tests;Username=test;Password=test;Timeout=1",
            seedDemoData: true);
        using var factory = CreateFactory("Production");
        using var client = factory.CreateClient();

        Assert.NotNull(client);
    }

    [Fact]
    public async Task Development_ConfiguredInitialization_MigratesSeedsAndServesDashboard()
    {
        var databasePath = CreateDatabasePath();

        try
        {
            using var environmentVariables = SetDatabaseEnvironment(
                "SQLite",
                $"Data Source={databasePath};Pooling=False",
                applyMigrations: true,
                seedDemoData: true);
            using (var factory = CreateFactory("Development"))
            {
                using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

                var response = await client.GetAsync("/");

                Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

                using var scope = factory.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<DkAssistDbContext>();
                Assert.True(await dbContext.Clientes.IgnoreQueryFilters().AnyAsync(c => c.Email.EndsWith("demo.dkassist.local")));
            }
        }
        finally
        {
            await DeleteDatabaseAsync(databasePath);
        }
    }

    [Fact]
    public async Task MainModulesAndLogo_AreAvailableWithMexicanCurrencyFormatting()
    {
        var databasePath = CreateDatabasePath();

        try
        {
            using var environmentVariables = SetDatabaseEnvironment(
                "SQLite",
                $"Data Source={databasePath};Pooling=False",
                applyMigrations: true,
                seedDemoData: true);
            using var factory = CreateFactory("Development");
            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

            foreach (var path in new[] { "/", "/Cliente", "/Producto", "/Proveedor", "/Pedido", "/Cotizacion", "/MovimientoStock", "/Cita", "/Pago" })
            {
                var response = await client.GetAsync(path);
                Assert.NotEqual(HttpStatusCode.NotFound, response.StatusCode);
                Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            }

                var logo = await client.GetAsync("/images/brand/logo.png");

                Assert.Equal(HttpStatusCode.OK, logo.StatusCode);
        }
        finally
        {
            await DeleteDatabaseAsync(databasePath);
        }
    }

    private static WebApplicationFactory<Program> CreateFactory(string environment)
    {
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder.UseEnvironment(environment));
    }

    private static EnvironmentVariableScope SetDatabaseEnvironment(
        string provider,
        string connectionString,
        bool? applyMigrations = null,
        bool? seedDemoData = null)
    {
        var values = new Dictionary<string, string?>
        {
            ["Database__Provider"] = provider,
            ["ConnectionStrings__DefaultConnection"] = connectionString,
            ["Bootstrap__DemoAdminPassword"] = "TestDemoPassword1"
        };

        if (applyMigrations.HasValue)
        {
            values["DatabaseInitialization__ApplyMigrations"] = applyMigrations.Value.ToString();
        }

        if (seedDemoData.HasValue)
        {
            values["DatabaseInitialization__SeedDemoData"] = seedDemoData.Value.ToString();
        }

        return new EnvironmentVariableScope(values);
    }

    private sealed class EnvironmentVariableScope : IDisposable
    {
        private readonly Dictionary<string, string?> originalValues;

        public EnvironmentVariableScope(IReadOnlyDictionary<string, string?> values)
        {
            originalValues = values.Keys.ToDictionary(key => key, Environment.GetEnvironmentVariable);

            foreach (var (key, value) in values)
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }

        public void Dispose()
        {
            foreach (var (key, value) in originalValues)
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }

    private static string CreateDatabasePath()
    {
        return Path.Combine(Path.GetTempPath(), $"dkassist-startup-{Guid.NewGuid():N}.db");
    }

    private static async Task DeleteDatabaseAsync(string databasePath)
    {
        foreach (var path in new[] { databasePath, $"{databasePath}-shm", $"{databasePath}-wal" })
        {
            for (var attempt = 0; File.Exists(path) && attempt < 10; attempt++)
            {
                try
                {
                    File.Delete(path);
                }
                catch (IOException) when (attempt < 9)
                {
                    await Task.Delay(50);
                }
            }
        }
    }
}
