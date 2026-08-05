using DkAssist.Domain.Models;
using DkAssist.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

namespace DkAssist.Tests.Infrastructure.Tests;

public sealed class TenantIsolationTests
{
    [Fact]
    public async Task SaveChanges_AssignsCurrentNegocioAndFiltersOtherBusinesses()
    {
        var options = new DbContextOptionsBuilder<DkAssistDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using (var otherContext = new DkAssistDbContext(options, new TenantProvider(9)))
        {
            otherContext.Clientes.Add(new Cliente { Nombre = "Cliente ajeno" });
            await otherContext.SaveChangesAsync();
        }

        await using var context = new DkAssistDbContext(options, new TenantProvider(7));
        context.Clientes.Add(new Cliente { Nombre = "Cliente propio" });
        await context.SaveChangesAsync();

        var clientes = await context.Clientes.ToListAsync();

        Assert.Single(clientes);
        Assert.Equal(7, clientes[0].NegocioId);
    }

    [Fact]
    public async Task SaveChanges_RejectsForeignKeyFromAnotherBusiness()
    {
        var options = new DbContextOptionsBuilder<DkAssistDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        int foreignClienteId;

        await using (var otherContext = new DkAssistDbContext(options, new TenantProvider(9)))
        {
            var cliente = new Cliente { Nombre = "Cliente ajeno" };
            otherContext.Clientes.Add(cliente);
            await otherContext.SaveChangesAsync();
            foreignClienteId = cliente.Id;
        }

        await using var context = new DkAssistDbContext(options, new TenantProvider(7));
        context.Pedidos.Add(new Pedido { ClienteId = foreignClienteId });

        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task SaveChanges_RejectsChangingAnExistingBusiness()
    {
        var options = new DbContextOptionsBuilder<DkAssistDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        await using var context = new DkAssistDbContext(options, new TenantProvider(7));
        var cliente = new Cliente { Nombre = "Cliente propio" };
        context.Clientes.Add(cliente);
        await context.SaveChangesAsync();

        cliente.NegocioId = 9;

        await Assert.ThrowsAsync<InvalidOperationException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Sqlite_EnforcesTenantForeignKeyAndRestrictsBusinessDeletion()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<DkAssistDbContext>()
            .UseSqlite(connection)
            .Options;

        await using (var context = new DkAssistDbContext(options, new TenantProvider(1)))
        {
            await context.Database.EnsureCreatedAsync();
            context.Negocios.Add(new Negocio { Id = 1, Nombre = "Negocio" });
            await context.SaveChangesAsync();
            context.Clientes.Add(new Cliente { Nombre = "Cliente" });
            await context.SaveChangesAsync();

        }

        await using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM \"Negocios\" WHERE \"Id\" = 1;";

        await Assert.ThrowsAsync<SqliteException>(() => command.ExecuteNonQueryAsync());

        command.CommandText = "INSERT INTO \"Clientes\" (\"NegocioId\", \"Nombre\", \"Telefono\", \"Email\", \"Direccion\", \"FechaRegistro\") VALUES (99, 'Invalid', '', '', '', CURRENT_TIMESTAMP);";

        await Assert.ThrowsAsync<SqliteException>(() => command.ExecuteNonQueryAsync());
    }

    [Fact]
    public void Model_ConfiguresTenantForeignKeysAndIndexes()
    {
        var options = new DbContextOptionsBuilder<DkAssistDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;
        using var context = new DkAssistDbContext(options);

        var tenantTypes = new[]
        {
            typeof(Cita), typeof(Cliente), typeof(Cotizacion), typeof(CotizacionItem),
            typeof(MovimientoStock), typeof(Pago), typeof(Pedido), typeof(PedidoItem),
            typeof(Producto), typeof(ProductoCaracteristica), typeof(Proveedor)
        };

        foreach (var tenantType in tenantTypes)
        {
            var entityType = context.Model.FindEntityType(tenantType)!;
            var foreignKey = Assert.Single(entityType.GetForeignKeys(), foreignKey =>
                foreignKey.PrincipalEntityType.ClrType == typeof(Negocio) &&
                foreignKey.Properties.Single().Name == nameof(ITenantEntity.NegocioId));

            Assert.Equal(DeleteBehavior.Restrict, foreignKey.DeleteBehavior);
            Assert.Contains(entityType.GetIndexes(), index =>
                index.Properties.Count == 1 && index.Properties[0].Name == nameof(ITenantEntity.NegocioId));
        }
    }

    private sealed class TenantProvider(int negocioId) : ITenantProvider
    {
        public int NegocioId { get; } = negocioId;
    }
}
