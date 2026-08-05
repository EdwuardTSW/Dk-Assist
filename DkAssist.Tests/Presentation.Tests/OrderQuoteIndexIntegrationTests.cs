using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using DkAssist.Domain.Authorization;
using DkAssist.Domain.Interfaces;
using DkAssist.Domain.Models;
using DkAssist.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;

namespace DkAssist.Tests.Presentation.Tests;

[Collection("Environment configuration")]
public sealed class OrderQuoteIndexIntegrationTests
{
    private const string TestScheme = "OrderQuoteIndex";

    [Theory]
    [InlineData("/Pedido", "Pedido #101", "Cliente relacionado")]
    [InlineData("/Cotizacion", "Cotización #201", "Cliente relacionado")]
    public async Task AuthenticatedIndex_RendersRepresentativeAndMissingNavigationRecords(
        string path,
        string missingRelationRecord,
        string relatedClient)
    {
        using var environment = new EnvironmentVariableScope(new Dictionary<string, string?>
        {
            ["Database__Provider"] = "SQLite",
            ["ConnectionStrings__DefaultConnection"] = "Data Source=:memory:",
            ["DatabaseInitialization__ApplyMigrations"] = "false",
            ["DatabaseInitialization__SeedDemoData"] = "false",
            ["IdentityBootstrap__Enabled"] = "false"
        });
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseEnvironment("Development")
            .ConfigureServices(services =>
            {
                services.RemoveAll<IPedidoRepository>();
                services.RemoveAll<ICotizacionRepository>();
                services.AddSingleton<IPedidoRepository, StubPedidoRepository>();
                services.AddSingleton<ICotizacionRepository, StubCotizacionRepository>();
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestScheme;
                    options.DefaultChallengeScheme = TestScheme;
                }).AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(TestScheme, _ => { });
            }));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        using var response = await client.GetAsync(path);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(missingRelationRecord, html);
        Assert.Contains(relatedClient, html);
        Assert.Contains("data-label=\"Acciones\"", html);
    }

    [Theory]
    [InlineData("/Pedido/Create", "Nuevo pedido")]
    [InlineData("/Cotizacion/Create", "Nueva cotización")]
    public async Task AuthenticatedCreate_LoadsSharedDbContextCatalogsWithoutConcurrentOperations(string path, string heading)
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"dkassist-order-quote-{Guid.NewGuid():N}.db");
        try
        {
            using var environment = new EnvironmentVariableScope(new Dictionary<string, string?>
            {
                ["Database__Provider"] = "SQLite",
                ["ConnectionStrings__DefaultConnection"] = $"Data Source={databasePath};Pooling=False",
                ["DatabaseInitialization__ApplyMigrations"] = "false",
                ["DatabaseInitialization__SeedDemoData"] = "false",
                ["IdentityBootstrap__Enabled"] = "false"
            });
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
                .UseEnvironment("Development")
                .ConfigureServices(services => services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestScheme;
                    options.DefaultChallengeScheme = TestScheme;
                }).AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(TestScheme, _ => { })));

            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DkAssistDbContext>();
                await db.Database.EnsureCreatedAsync();
                db.Negocios.Add(new Negocio { Id = 1, Nombre = "Negocio de prueba" });
                db.Clientes.Add(new Cliente { Id = 1, NegocioId = 1, Nombre = "Cliente de prueba" });
                db.Productos.Add(new Producto { Id = 1, NegocioId = 1, Nombre = "Producto de prueba", SKU = "SKU-001", Precio = 99m });
                await db.SaveChangesAsync();
            }

            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            using var response = await client.GetAsync(path);
            var html = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(heading, html);
            Assert.Contains("Cliente de prueba", html);
            Assert.Contains("Producto de prueba", html);
        }
        finally
        {
            await DeleteDatabaseAsync(databasePath);
        }
    }

    private sealed class StubPedidoRepository : IPedidoRepository
    {
        public Task<List<Pedido>> ObtenerTodosAsync() => Task.FromResult(new List<Pedido>
        {
            new() { Id = 100, ClienteId = 1, Cliente = new Cliente { Nombre = "Cliente relacionado" }, Fecha = new DateTime(2026, 8, 4, 15, 30, 0, DateTimeKind.Utc), Estado = "Pendiente", Total = 1250.50m },
            new() { Id = 101, ClienteId = 99, Cliente = null, Fecha = new DateTime(2026, 8, 5, 18, 0, 0, DateTimeKind.Utc), Estado = "En revisión", Total = 0m }
        });

        public Task<Pedido?> ObtenerPorIdAsync(int id) => Task.FromResult<Pedido?>(null);
        public Task AgregarAsync(Pedido pedido) => throw new NotSupportedException();
        public Task ActualizarAsync(Pedido pedido) => throw new NotSupportedException();
        public Task EliminarAsync(int id) => throw new NotSupportedException();
    }

    private sealed class StubCotizacionRepository : ICotizacionRepository
    {
        public Task<List<Cotizacion>> ObtenerTodosAsync() => Task.FromResult(new List<Cotizacion>
        {
            new() { Id = 200, ClienteId = 1, Cliente = new Cliente { Nombre = "Cliente relacionado" }, Fecha = new DateTime(2026, 8, 4, 15, 30, 0, DateTimeKind.Utc), Vigencia = new DateTime(2026, 8, 20), Estado = "Vigente", Total = 2300m },
            new() { Id = 201, ClienteId = 99, Cliente = null, Fecha = new DateTime(2026, 8, 5, 18, 0, 0, DateTimeKind.Utc), Vigencia = new DateTime(2026, 8, 21), Estado = "Borrador", Total = 0m }
        });

        public Task<Cotizacion?> ObtenerPorIdAsync(int id) => Task.FromResult<Cotizacion?>(null);
        public Task AgregarAsync(Cotizacion cotizacion) => throw new NotSupportedException();
        public Task ActualizarAsync(Cotizacion cotizacion) => throw new NotSupportedException();
        public Task EliminarAsync(int id) => throw new NotSupportedException();
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var identity = new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, "integration@example.test"), new Claim(ClaimTypes.Role, DkRoles.Empleado), new Claim("NegocioId", "1")],
                TestScheme);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), TestScheme)));
        }
    }

    private sealed class EnvironmentVariableScope : IDisposable
    {
        private readonly Dictionary<string, string?> originalValues;

        public EnvironmentVariableScope(IReadOnlyDictionary<string, string?> values)
        {
            originalValues = values.Keys.ToDictionary(key => key, Environment.GetEnvironmentVariable);
            foreach (var (key, value) in values) Environment.SetEnvironmentVariable(key, value);
        }

        public void Dispose()
        {
            foreach (var (key, value) in originalValues) Environment.SetEnvironmentVariable(key, value);
        }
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
