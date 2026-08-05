using System.Net;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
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
public sealed class QuickCreateIntegrationTests
{
    private const string Scheme = "QuickCreateTests";

    [Fact]
    public async Task QuickCreate_EnforcesValidationRolesAntiforgeryAndTenantAssignment()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"dkassist-quick-create-{Guid.NewGuid():N}.db");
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
                    options.DefaultAuthenticateScheme = Scheme;
                    options.DefaultChallengeScheme = Scheme;
                }).AddScheme<AuthenticationSchemeOptions, QuickCreateAuthenticationHandler>(Scheme, _ => { })));

            await using (var scope = factory.Services.CreateAsyncScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<DkAssistDbContext>();
                await db.Database.EnsureCreatedAsync();
                db.Negocios.AddRange(new Negocio { Id = 1, Nombre = "Negocio uno" }, new Negocio { Id = 2, Nombre = "Negocio dos" });
                db.Productos.Add(new Producto { NegocioId = 1, Nombre = "Existente", Descripcion = "Producto existente", Precio = 10m, SKU = "GEN-0001" });
                await db.SaveChangesAsync();
            }

            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            var employeeToken = await GetAntiforgeryTokenAsync(client, "/Pedido/Create", "employee:1");
            var adminToken = await GetAntiforgeryTokenAsync(client, "/Producto/Create", "admin:1");

            using (var noTokenRequest = new HttpRequestMessage(HttpMethod.Post, "/Cliente/QuickCreate") { Content = new FormUrlEncodedContent(new Dictionary<string, string>()) })
            {
                noTokenRequest.Headers.Add("X-Test-Identity", "employee:1");
                using var noTokenResponse = await client.SendAsync(noTokenRequest);
                Assert.Equal(HttpStatusCode.BadRequest, noTokenResponse.StatusCode);
            }

            using var clientCreated = await PostAsync(client, "/Cliente/QuickCreate", "employee:1", employeeToken, new Dictionary<string, string>
            {
                ["Nombre"] = "Cliente rápido",
                ["Telefono"] = "9991234567",
                ["Email"] = "rapido@example.test",
                ["Direccion"] = "Calle 1"
            });
            Assert.Equal(HttpStatusCode.OK, clientCreated.StatusCode);
            using (var json = JsonDocument.Parse(await clientCreated.Content.ReadAsStringAsync()))
            {
                Assert.True(json.RootElement.GetProperty("id").GetInt32() > 0);
                Assert.Equal("Cliente rápido", json.RootElement.GetProperty("nombre").GetString());
            }

            using var invalidClient = await PostAsync(client, "/Cliente/QuickCreate", "employee:1", employeeToken, new Dictionary<string, string> { ["Nombre"] = "" });
            Assert.Equal(HttpStatusCode.BadRequest, invalidClient.StatusCode);

            using var crossTenantClient = await PostAsync(client, "/Cliente/QuickCreate", "employee:1", employeeToken, new Dictionary<string, string>
            {
                ["Nombre"] = "Cliente cruzado", ["Telefono"] = "9991234567", ["Email"] = "cross@example.test", ["Direccion"] = "Calle 2", ["NegocioId"] = "2"
            });
            Assert.Equal(HttpStatusCode.BadRequest, crossTenantClient.StatusCode);

            using var productCreated = await PostAsync(client, "/Producto/QuickCreate", "admin:1", adminToken, new Dictionary<string, string>
            {
                ["Nombre"] = "Producto rápido", ["Descripcion"] = "Creado sin salir", ["Precio"] = "25.50", ["Stock"] = "4", ["Categoria"] = "0"
            });
            Assert.Equal(HttpStatusCode.OK, productCreated.StatusCode);
            using (var json = JsonDocument.Parse(await productCreated.Content.ReadAsStringAsync()))
            {
                Assert.True(json.RootElement.GetProperty("id").GetInt32() > 0);
                Assert.Equal("Producto rápido", json.RootElement.GetProperty("nombre").GetString());
                Assert.Equal("GEN-0002", json.RootElement.GetProperty("sku").GetString());
            }

            using var employeeProduct = await PostAsync(client, "/Producto/QuickCreate", "employee:1", employeeToken, new Dictionary<string, string>
            {
                ["Nombre"] = "Sin permiso", ["Descripcion"] = "No debe persistirse", ["Precio"] = "5", ["Stock"] = "0", ["Categoria"] = "0"
            });
            Assert.Equal(HttpStatusCode.Forbidden, employeeProduct.StatusCode);

            using var invalidProduct = await PostAsync(client, "/Producto/QuickCreate", "admin:1", adminToken, new Dictionary<string, string>
            {
                ["Nombre"] = "X", ["Descripcion"] = "", ["Precio"] = "0", ["Stock"] = "-1", ["Categoria"] = "999"
            });
            Assert.Equal(HttpStatusCode.BadRequest, invalidProduct.StatusCode);

            using var crossTenantProduct = await PostAsync(client, "/Producto/QuickCreate", "admin:1", adminToken, new Dictionary<string, string>
            {
                ["Nombre"] = "Producto cruzado", ["Descripcion"] = "No debe persistirse", ["Precio"] = "5", ["Stock"] = "0", ["Categoria"] = "0", ["NegocioId"] = "2"
            });
            Assert.Equal(HttpStatusCode.BadRequest, crossTenantProduct.StatusCode);

            using var duplicateSku = await PostAsync(client, "/Producto/QuickCreate", "admin:1", adminToken, new Dictionary<string, string>
            {
                ["Nombre"] = "SKU manipulado", ["Descripcion"] = "No debe persistirse", ["Precio"] = "5", ["Stock"] = "0", ["Categoria"] = "0", ["SKU"] = "GEN-0001"
            });
            Assert.Equal(HttpStatusCode.BadRequest, duplicateSku.StatusCode);

            using var anonymous = await client.PostAsync("/Cliente/QuickCreate", new FormUrlEncodedContent(new Dictionary<string, string>()));
            Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);

            await using var verificationScope = factory.Services.CreateAsyncScope();
            var verificationDb = verificationScope.ServiceProvider.GetRequiredService<DkAssistDbContext>();
            var savedClient = await verificationDb.Clientes.IgnoreQueryFilters().SingleAsync(item => item.Email == "rapido@example.test");
            var savedProduct = await verificationDb.Productos.IgnoreQueryFilters().SingleAsync(item => item.Nombre == "Producto rápido");
            Assert.Equal(1, savedClient.NegocioId);
            Assert.Equal(1, savedProduct.NegocioId);
            Assert.False(await verificationDb.Clientes.IgnoreQueryFilters().AnyAsync(item => item.Email == "cross@example.test"));
            Assert.False(await verificationDb.Productos.IgnoreQueryFilters().AnyAsync(item => item.Nombre == "Sin permiso" || item.Nombre == "SKU manipulado" || item.Nombre == "Producto cruzado"));
        }
        finally
        {
            await DeleteDatabaseAsync(databasePath);
        }
    }

    [Theory]
    [InlineData("/Pedido/Create", "data-quick-create=\"client\"", "data-quick-create=\"product\"")]
    [InlineData("/Cotizacion/Create", "data-quick-create=\"client\"", "data-quick-create=\"product\"")]
    [InlineData("/Cita/Create", "data-quick-create=\"client\"", "data-related-entity=\"client\"")]
    [InlineData("/MovimientoStock/Create", "data-quick-create=\"product\"", "data-related-entity=\"product\"")]
    public async Task RelatedForms_RenderQuickCreateWithoutNewTabs(string path, string firstMarker, string secondMarker)
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"dkassist-quick-form-{Guid.NewGuid():N}.db");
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
            using var factory = CreateFactory();
            await using (var scope = factory.Services.CreateAsyncScope())
            {
                await scope.ServiceProvider.GetRequiredService<DkAssistDbContext>().Database.EnsureCreatedAsync();
            }
            using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
            using var request = new HttpRequestMessage(HttpMethod.Get, path);
            request.Headers.Add("X-Test-Identity", "admin:1");
            using var response = await client.SendAsync(request);
            var html = await response.Content.ReadAsStringAsync();

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains(firstMarker, html);
            Assert.Contains(secondMarker, html);
            Assert.DoesNotContain("target=\"_blank\"", html);
        }
        finally
        {
            await DeleteDatabaseAsync(databasePath);
        }
    }

    private static WebApplicationFactory<Program> CreateFactory() => new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
        .UseEnvironment("Development")
        .ConfigureServices(services => services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = Scheme;
            options.DefaultChallengeScheme = Scheme;
        }).AddScheme<AuthenticationSchemeOptions, QuickCreateAuthenticationHandler>(Scheme, _ => { })));

    private static async Task<string> GetAntiforgeryTokenAsync(HttpClient client, string path, string identity)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add("X-Test-Identity", identity);
        using var response = await client.SendAsync(request);
        response.EnsureSuccessStatusCode();
        var html = await response.Content.ReadAsStringAsync();
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        Assert.True(match.Success, "No se encontró el token antiforgery.");
        return WebUtility.HtmlDecode(match.Groups[1].Value);
    }

    private static Task<HttpResponseMessage> PostAsync(HttpClient client, string path, string identity, string token, Dictionary<string, string> values)
    {
        values["__RequestVerificationToken"] = token;
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = new FormUrlEncodedContent(values) };
        request.Headers.Add("X-Test-Identity", identity);
        return client.SendAsync(request);
    }

    private sealed class QuickCreateAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var value = Request.Headers["X-Test-Identity"].ToString();
            if (string.IsNullOrWhiteSpace(value)) return Task.FromResult(AuthenticateResult.NoResult());
            var parts = value.Split(':');
            var role = parts[0] == "admin" ? DkRoles.Administrador : DkRoles.Empleado;
            var identity = new ClaimsIdentity(
                [new Claim(ClaimTypes.Name, "quick-create@example.test"), new Claim(ClaimTypes.Role, role), new Claim("NegocioId", parts[1])],
                QuickCreateIntegrationTests.Scheme);
            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), QuickCreateIntegrationTests.Scheme)));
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
                try { File.Delete(path); }
                catch (IOException) when (attempt < 9) { await Task.Delay(50); }
            }
        }
    }
}
