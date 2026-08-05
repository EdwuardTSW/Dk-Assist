using System.Net;
using DkAssist.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DkAssist.Tests.Presentation.Tests;

public class DatabaseInitializationIntegrationTests
{
    [Fact]
    public async Task Production_DefaultOptions_DoNotMigrateOrSeed()
    {
        var databasePath = CreateDatabasePath();
        File.Create(databasePath).Dispose();

        try
        {
            using (var factory = CreateFactory("Production", databasePath))
            {
                using var client = factory.CreateClient();

                await using var connection = OpenDatabase(databasePath);
                var tableCount = await ExecuteCountAsync(connection, "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table'");

                Assert.Equal(0, tableCount);
            }
        }
        finally
        {
            await DeleteDatabaseAsync(databasePath);
        }
    }

    [Fact]
    public async Task Production_DefaultOptions_DoNotSeedDemoData()
    {
        var databasePath = CreateDatabasePath();
        File.Create(databasePath).Dispose();

        try
        {
            using (var factory = CreateFactory("Production", databasePath))
            {
                using var client = factory.CreateClient();

                await using var connection = OpenDatabase(databasePath);
                var demoClientCount = await ExecuteCountAsync(connection, "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Clientes'");

                Assert.Equal(0, demoClientCount);
            }
        }
        finally
        {
            await DeleteDatabaseAsync(databasePath);
        }
    }

    [Fact]
    public async Task Development_ConfiguredInitialization_MigratesSeedsAndServesDashboard()
    {
        var databasePath = CreateDatabasePath();

        try
        {
            using (var factory = CreateFactory(
                "Development",
                databasePath,
                applyMigrations: true,
                seedDemoData: true))
            {
                using var client = factory.CreateClient();

                var response = await client.GetAsync("/");

                Assert.Equal(HttpStatusCode.OK, response.StatusCode);

                using var scope = factory.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<DkAssistDbContext>();
                Assert.True(await dbContext.Clientes.AnyAsync(c => c.Email.EndsWith("demo.dkassist.local")));
            }
        }
        finally
        {
            await DeleteDatabaseAsync(databasePath);
        }
    }

    private static WebApplicationFactory<Program> CreateFactory(
        string environment,
        string databasePath,
        bool? applyMigrations = null,
        bool? seedDemoData = null)
    {
        return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment(environment);
            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                var settings = new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = $"Data Source={databasePath};Pooling=False"
                };

                if (applyMigrations.HasValue)
                {
                    settings["DatabaseInitialization:ApplyMigrations"] = applyMigrations.Value.ToString();
                }

                if (seedDemoData.HasValue)
                {
                    settings["DatabaseInitialization:SeedDemoData"] = seedDemoData.Value.ToString();
                }

                configuration.AddInMemoryCollection(settings);
            });
        });
    }

    private static SqliteConnection OpenDatabase(string databasePath)
    {
        var connection = new SqliteConnection($"Data Source={databasePath};Mode=ReadWrite;Pooling=False");
        connection.Open();
        return connection;
    }

    private static async Task<long> ExecuteCountAsync(SqliteConnection connection, string commandText)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = commandText;
        return (long)(await command.ExecuteScalarAsync())!;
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
