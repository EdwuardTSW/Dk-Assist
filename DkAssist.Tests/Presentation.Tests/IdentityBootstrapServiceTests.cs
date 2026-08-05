using DkAssist.Domain.Authorization;
using DkAssist.Domain.Models;
using DkAssist.Infrastructure.Data;
using DkAssist.Presentation.Configuration;
using DkAssist.Presentation.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DkAssist.Tests.Presentation.Tests;

public sealed class IdentityBootstrapServiceTests
{
    [Fact]
    public async Task InitializeAsync_CreatesLegacyAdministratorAndIsIdempotent()
    {
        await using var fixture = await Fixture.CreateAsync(enabled: true, email: "admin@example.test", password: "Password1!");
        fixture.Context.Negocios.Add(new Negocio { Id = 1, Nombre = "Negocio legado" });
        await fixture.Context.SaveChangesAsync();

        await fixture.Service.InitializeAsync();
        await fixture.Service.InitializeAsync();

        var user = await fixture.Context.Users.SingleAsync();
        Assert.Equal(1, user.NegocioId);
        Assert.Equal("admin@example.test", user.Email);
        Assert.Equal(1, await fixture.Context.UserRoles.CountAsync());
        Assert.True(await fixture.RoleManager.RoleExistsAsync(DkRoles.Administrador));
    }

    [Fact]
    public async Task InitializeAsync_DoesNothingWhenDisabledOrConfigurationIsIncomplete()
    {
        await using var disabled = await Fixture.CreateAsync(enabled: false, email: "admin@example.test", password: "Password1!");
        await disabled.Service.InitializeAsync();
        Assert.Empty(await disabled.Context.Users.ToListAsync());

        await using var incomplete = await Fixture.CreateAsync(enabled: true, email: "admin@example.test", password: null);
        incomplete.Context.Negocios.Add(new Negocio { Id = 1, Nombre = "Negocio legado" });
        await incomplete.Context.SaveChangesAsync();
        await incomplete.Service.InitializeAsync();
        Assert.Empty(await incomplete.Context.Users.ToListAsync());
    }

    [Fact]
    public async Task InitializeAsync_DoesNotCreateAnythingWhenLegacyBusinessDoesNotExist()
    {
        await using var fixture = await Fixture.CreateAsync(enabled: true, email: "admin@example.test", password: "Password1!");

        await fixture.Service.InitializeAsync();

        Assert.Empty(await fixture.Context.Users.ToListAsync());
        Assert.Empty(await fixture.Context.UserRoles.ToListAsync());
    }

    [Fact]
    public async Task InitializeAsync_DoesNotAlterAnAccountFromAnotherBusiness()
    {
        await using var fixture = await Fixture.CreateAsync(enabled: true, email: "admin@example.test", password: "Password1!");
        fixture.Context.Negocios.AddRange(
            new Negocio { Id = 1, Nombre = "Negocio legado" },
            new Negocio { Id = 2, Nombre = "Otro negocio" });
        await fixture.Context.SaveChangesAsync();
        var user = new ApplicationUser { UserName = "admin@example.test", Email = "admin@example.test", NegocioId = 2 };
        Assert.True((await fixture.UserManager.CreateAsync(user, "Password1!")).Succeeded);

        await fixture.Service.InitializeAsync();

        Assert.Equal(2, (await fixture.Context.Users.SingleAsync()).NegocioId);
        Assert.Empty(await fixture.Context.UserRoles.ToListAsync());
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly SqliteConnection connection;
        private readonly ServiceProvider services;

        private Fixture(SqliteConnection connection, ServiceProvider services)
        {
            this.connection = connection;
            this.services = services;
            Context = services.GetRequiredService<DkAssistDbContext>();
            UserManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            RoleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            Service = new IdentityBootstrapService(
                Context,
                UserManager,
                RoleManager,
                services.GetRequiredService<IOptions<IdentityBootstrapOptions>>(),
                NullLogger<IdentityBootstrapService>.Instance);
        }

        public DkAssistDbContext Context { get; }
        public UserManager<ApplicationUser> UserManager { get; }
        public RoleManager<IdentityRole> RoleManager { get; }
        public IdentityBootstrapService Service { get; }

        public static async Task<Fixture> CreateAsync(bool enabled, string? email, string? password)
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var services = new ServiceCollection();
            services.AddLogging();
            services.AddDbContext<DkAssistDbContext>(options => options.UseSqlite(connection));
            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<DkAssistDbContext>();
            services.Configure<IdentityBootstrapOptions>(options =>
            {
                options.Enabled = enabled;
                options.Email = email;
                options.Password = password;
            });
            var provider = services.BuildServiceProvider();
            await provider.GetRequiredService<DkAssistDbContext>().Database.EnsureCreatedAsync();
            return new Fixture(connection, provider);
        }

        public async ValueTask DisposeAsync()
        {
            await Context.DisposeAsync();
            await services.DisposeAsync();
            await connection.DisposeAsync();
        }
    }
}
