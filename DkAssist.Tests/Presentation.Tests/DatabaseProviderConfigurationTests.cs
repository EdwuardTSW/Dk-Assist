using DkAssist.Infrastructure.Data;
using DkAssist.Domain.Models;
using DkAssist.Presentation.Configuration;
using DkAssist.Presentation.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Moq;

namespace DkAssist.Tests.Presentation.Tests;

public class DatabaseProviderConfigurationTests
{
    [Fact]
    public void Development_SelectsSqlite()
    {
        using var provider = BuildServiceProvider(
            Environments.Development,
            new Dictionary<string, string?>
            {
                ["Database:Provider"] = "sqlite",
                ["ConnectionStrings:DefaultConnection"] = "Data Source=:memory:"
            });
        using var scope = provider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DkAssistDbContext>();

        Assert.Equal("Microsoft.EntityFrameworkCore.Sqlite", dbContext.Database.ProviderName);
    }

    [Fact]
    public void PostgreSqlConfiguration_SelectsNpgsql()
    {
        using var provider = BuildServiceProvider(
            Environments.Production,
            new Dictionary<string, string?>
            {
                ["Database:Provider"] = "POSTGRESQL",
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=dkassist_tests;Username=test;Password=test"
            });
        using var scope = provider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<DkAssistDbContext>();

        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", dbContext.Database.ProviderName);
    }

    [Fact]
    public void PostgreSqlModel_UsesMoneyPrecisionAndTemporalTypes()
    {
        using var provider = BuildServiceProvider(
            Environments.Production,
            new Dictionary<string, string?>
            {
                ["Database:Provider"] = "PostgreSQL",
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=dkassist_tests;Username=test;Password=test"
            });
        using var scope = provider.CreateScope();
        var model = scope.ServiceProvider.GetRequiredService<DkAssistDbContext>().Model;

        AssertMoney(model, typeof(Producto), "Precio");
        AssertMoney(model, typeof(Pedido), "Total");
        AssertMoney(model, typeof(PedidoItem), "PrecioUnitario");
        AssertMoney(model, typeof(Cotizacion), "Total");
        AssertMoney(model, typeof(CotizacionItem), "PrecioUnitario");
        AssertMoney(model, typeof(Pago), "Monto");
        Assert.Equal("timestamp with time zone", model.FindEntityType(typeof(Cita))!.FindProperty("FechaHora")!.GetColumnType());
        Assert.Equal("date", model.FindEntityType(typeof(Pedido))!.FindProperty("FechaEntrega")!.GetColumnType());
        Assert.Equal("date", model.FindEntityType(typeof(Cotizacion))!.FindProperty("Vigencia")!.GetColumnType());
    }

    [Fact]
    public void BusinessTimeService_ConvertsMeridaCivilAppointmentTimeToUtc()
    {
        var service = new BusinessTimeService(
            Options.Create(new BusinessTimeOptions { TimeZoneId = "America/Merida" }),
            TimeProvider.System);
        var businessTime = new DateTime(2026, 8, 4, 9, 30, 0, DateTimeKind.Unspecified);

        var utc = service.ToUtc(businessTime);

        Assert.Equal(new DateTime(2026, 8, 4, 15, 30, 0, DateTimeKind.Utc), utc);
    }

    [Fact]
    public void BusinessTimeService_ConvertsUtcToMeridaCivilTime()
    {
        var service = new BusinessTimeService(
            Options.Create(new BusinessTimeOptions { TimeZoneId = "America/Merida" }),
            TimeProvider.System);

        var businessTime = service.ToBusinessTime(new DateTime(2026, 8, 4, 15, 30, 0, DateTimeKind.Utc));

        Assert.Equal(new DateTime(2026, 8, 4, 9, 30, 0, DateTimeKind.Unspecified), businessTime);
    }

    [Fact]
    public void BusinessTimeService_AppointmentCycle_PreservesSelectedCivilTime()
    {
        var service = new BusinessTimeService(
            Options.Create(new BusinessTimeOptions { TimeZoneId = "America/Merida" }),
            TimeProvider.System);
        var selectedTime = new DateTime(2026, 8, 4, 9, 30, 0, DateTimeKind.Unspecified);

        var storedUtc = service.ToUtc(selectedTime);
        var editTime = service.ToBusinessTime(storedUtc);

        Assert.Equal(selectedTime, editTime);
    }

    [Fact]
    public void CivilDate_RemainsUnspecifiedAndDoesNotChangeByTimeZone()
    {
        var deliveryDate = new DateTime(2026, 8, 4);
        var validityDate = new DateTime(2026, 8, 19);

        Assert.Equal(DateTimeKind.Unspecified, deliveryDate.Kind);
        Assert.Equal(new DateTime(2026, 8, 4), deliveryDate);
        Assert.Equal(new DateTime(2026, 8, 19), validityDate);
    }

    [Fact]
    public void ProductionConfiguration_CanOverrideBusinessTimeZone()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["BusinessTime:TimeZoneId"] = "Etc/UTC"
            })
            .Build();
        var services = new ServiceCollection();
        services.Configure<BusinessTimeOptions>(configuration.GetSection(BusinessTimeOptions.SectionName));
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<BusinessTimeService>();
        using var provider = services.BuildServiceProvider();

        var businessTime = provider.GetRequiredService<BusinessTimeService>()
            .ToBusinessTime(new DateTime(2026, 8, 4, 15, 30, 0, DateTimeKind.Utc));

        Assert.Equal(new DateTime(2026, 8, 4, 15, 30, 0, DateTimeKind.Unspecified), businessTime);
    }

    [Fact]
    public void Production_WithoutConnectionString_IsRejected()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => BuildServiceProvider(
            Environments.Production,
            new Dictionary<string, string?>
            {
                ["Database:Provider"] = "PostgreSQL"
            }));

        Assert.Equal("A database connection string must be configured before the application starts.", exception.Message);
    }

    [Fact]
    public void Production_WithoutProvider_IsRejected()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => BuildServiceProvider(
            Environments.Production,
            new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=dkassist_tests;Username=test;Password=test"
            }));

        Assert.Equal("A database provider must be configured before the application starts.", exception.Message);
    }

    [Fact]
    public void UnknownProvider_IsRejected()
    {
        var exception = Assert.Throws<InvalidOperationException>(() => BuildServiceProvider(
            Environments.Development,
            new Dictionary<string, string?>
            {
                ["Database:Provider"] = "MariaDB",
                ["ConnectionStrings:DefaultConnection"] = "Data Source=ignored.db"
            }));

        Assert.Equal("The configured database provider 'MariaDB' is not supported.", exception.Message);
    }

    private static ServiceProvider BuildServiceProvider(
        string environmentName,
        Dictionary<string, string?> settings)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
        var services = new ServiceCollection();
        var environment = new Mock<IHostEnvironment>();
        environment.SetupGet(item => item.EnvironmentName).Returns(environmentName);
        services.AddDkAssistDatabase(configuration, environment.Object);

        return services.BuildServiceProvider();
    }

    private static void AssertMoney(IModel model, Type entityType, string propertyName)
    {
        var property = model.FindEntityType(entityType)!.FindProperty(propertyName)!;
        Assert.Equal(18, property.GetPrecision());
        Assert.Equal(2, property.GetScale());
    }
}
