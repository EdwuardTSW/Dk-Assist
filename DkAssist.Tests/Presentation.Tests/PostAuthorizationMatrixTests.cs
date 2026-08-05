using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using DkAssist.Domain.Authorization;
using DkAssist.Domain.Models;
using DkAssist.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DkAssist.Tests.Presentation.Tests;

[Collection("Environment configuration")]
public sealed class PostAuthorizationMatrixTests
{
    private const string PostMatrixScheme = "PostMatrix";
    private static readonly string[] BusinessPosts =
    [
        "/Cliente/Create", "/Cliente/Edit/1", "/Cliente/Delete/1",
        "/Producto/Create", "/Producto/Edit/1", "/Producto/Delete/1",
        "/Proveedor/Create", "/Proveedor/Edit/1", "/Proveedor/Delete/1",
        "/Pedido/Create", "/Pedido/Edit/1", "/Pedido/Delete/1",
        "/Cotizacion/Create", "/Cotizacion/CrearDesdePedido", "/Cotizacion/Edit/1", "/Cotizacion/Delete/1",
        "/MovimientoStock/Create", "/MovimientoStock/Edit/1", "/MovimientoStock/Delete/1",
        "/Cita/Create", "/Cita/Edit/1", "/Cita/Delete/1",
        "/Pago/Create", "/Pago/Edit/1", "/Pago/Delete/1"
    ];

    [Fact]
    public async Task EveryPost_RequiresAuthorizationAndAntiforgeryWithoutChangingTheDatabase()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"dkassist-post-matrix-{Guid.NewGuid():N}.db");
        try
        {
            using var environment = new EnvironmentVariableScope(new Dictionary<string, string?>
            {
                ["Database__Provider"] = "SQLite",
                ["ConnectionStrings__DefaultConnection"] = $"Data Source={databasePath};Pooling=False",
                ["DatabaseInitialization__ApplyMigrations"] = "false",
                ["DatabaseInitialization__SeedDemoData"] = "false"
            });
            using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
                .UseEnvironment("Development")
                .ConfigureServices(services => services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = PostMatrixScheme;
                    options.DefaultChallengeScheme = PostMatrixScheme;
                }).AddScheme<AuthenticationSchemeOptions, MatrixAuthenticationHandler>(PostMatrixScheme, _ => { })));
            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            await using var scope = factory.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<DkAssistDbContext>();
            await db.Database.EnsureCreatedAsync();
            db.Negocios.Add(new Negocio { Id = 1, Nombre = "Propio" });
            db.Clientes.Add(new Cliente { Nombre = "Cliente propio", NegocioId = 1 });
            await db.SaveChangesAsync();
            var initialClientes = await db.Clientes.IgnoreQueryFilters().CountAsync();
            var initialNegocios = await db.Negocios.CountAsync();

            foreach (var path in BusinessPosts)
            {
                await AssertStatusAsync(client, path, null, HttpStatusCode.Unauthorized);
                await AssertStatusAsync(client, path, "admin:1", HttpStatusCode.BadRequest);
                await AssertStatusAsync(client, path, "employee:1", HttpStatusCode.BadRequest);
                await AssertStatusAsync(client, path, "employee:2", HttpStatusCode.BadRequest);
            }

            await AssertStatusAsync(client, "/Account/Login", null, HttpStatusCode.Unauthorized);
            await AssertStatusAsync(client, "/Account/Register", null, HttpStatusCode.Unauthorized);
            await AssertStatusAsync(client, "/Account/Logout", null, HttpStatusCode.Unauthorized);
            foreach (var identity in new[] { "admin:1", "employee:1", "employee:2" })
            {
                await AssertStatusAsync(client, "/Account/Login", identity, HttpStatusCode.BadRequest);
                await AssertStatusAsync(client, "/Account/Register", identity, HttpStatusCode.BadRequest);
                await AssertStatusAsync(client, "/Account/Logout", identity, HttpStatusCode.BadRequest);
            }

            db.ChangeTracker.Clear();
            Assert.Equal(initialClientes, await db.Clientes.IgnoreQueryFilters().CountAsync());
            Assert.Equal(initialNegocios, await db.Negocios.CountAsync());
        }
        finally
        {
            foreach (var path in new[] { databasePath, $"{databasePath}-shm", $"{databasePath}-wal" })
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }
    }

    private static async Task AssertStatusAsync(HttpClient client, string path, string? identity, HttpStatusCode expected)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path);
        if (identity is not null) request.Headers.Add("X-Test-Identity", identity);
        using var response = await client.SendAsync(request);
        Assert.Equal(expected, response.StatusCode);
    }

    private sealed class MatrixAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var value = Request.Headers["X-Test-Identity"].ToString();
            if (string.IsNullOrWhiteSpace(value)) return Task.FromResult(AuthenticateResult.NoResult());
            var parts = value.Split(':');
            var role = parts[0];
            var tenant = parts[1];
            var identity = new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, "matrix@example.test"), new Claim(ClaimTypes.Role, role == "admin" ? DkRoles.Administrador : DkRoles.Empleado), new Claim("NegocioId", tenant)],
                PostMatrixScheme);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), PostMatrixScheme)));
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
}
