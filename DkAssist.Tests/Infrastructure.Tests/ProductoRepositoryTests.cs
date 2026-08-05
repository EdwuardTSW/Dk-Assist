using DkAssist.Domain.Models;
using DkAssist.Infrastructure.Repositories;

namespace DkAssist.Tests.Infrastructure.Tests;

    public class ProductoRepositoryTests
    {
    [Fact]
        public async Task AgregarAsync_ConProductoValido_PersisteEnBaseDeDatos()
    {
        // Arrange
        using var context = InfrastructureTestHelper.NewContext();
        var repo = new ProductoRepository(context);
        var producto = new Producto
        {
            Nombre = "Agenda artesanal",
            Descripcion = "Agenda personalizada de tapa dura",
            Precio = 19.99m,
            Stock = 12,
            SKU = "AGD-001"
        };

        // Act
        await repo.AgregarAsync(producto);

        // Assert
            Assert.Single(await repo.ObtenerTodosAsync());
        }

        [Fact]
        public async Task EliminarAsync_SinDependencias_EliminaProducto()
        {
            using var context = InfrastructureTestHelper.NewContext();
            var repo = new ProductoRepository(context);
            var producto = CrearProducto();
            await repo.AgregarAsync(producto);

            var eliminado = await repo.EliminarAsync(producto.Id);

            Assert.True(eliminado);
            Assert.Null(await repo.ObtenerPorIdAsync(producto.Id));
        }

        [Fact]
        public async Task EliminarAsync_ConMovimientoStock_NoEliminaProducto()
        {
            using var context = InfrastructureTestHelper.NewContext();
            var repo = new ProductoRepository(context);
            var producto = CrearProducto();
            await repo.AgregarAsync(producto);
            context.MovimientosStock.Add(new MovimientoStock
            {
                ProductoId = producto.Id,
                Tipo = MovimientoStockTipo.Entrada,
                Cantidad = 1,
                Fecha = DateTime.UtcNow,
                Motivo = "Inventario inicial"
            });
            await context.SaveChangesAsync();

            var eliminado = await repo.EliminarAsync(producto.Id);

            Assert.False(eliminado);
            Assert.NotNull(await repo.ObtenerPorIdAsync(producto.Id));
        }

        [Fact]
        public async Task EliminarAsync_ConPedidoItem_NoEliminaProducto()
        {
            using var context = InfrastructureTestHelper.NewContext();
            var repo = new ProductoRepository(context);
            var producto = CrearProducto();
            await repo.AgregarAsync(producto);
            context.PedidoItems.Add(new PedidoItem { ProductoId = producto.Id });
            await context.SaveChangesAsync();

            var eliminado = await repo.EliminarAsync(producto.Id);

            Assert.False(eliminado);
            Assert.NotNull(await repo.ObtenerPorIdAsync(producto.Id));
        }

        [Fact]
        public async Task EliminarAsync_ConCotizacionItem_NoEliminaProducto()
        {
            using var context = InfrastructureTestHelper.NewContext();
            var repo = new ProductoRepository(context);
            var producto = CrearProducto();
            await repo.AgregarAsync(producto);
            context.CotizacionItems.Add(new CotizacionItem { ProductoId = producto.Id });
            await context.SaveChangesAsync();

            var eliminado = await repo.EliminarAsync(producto.Id);

            Assert.False(eliminado);
            Assert.NotNull(await repo.ObtenerPorIdAsync(producto.Id));
        }

        private static Producto CrearProducto() => new()
        {
            Nombre = "Agenda artesanal",
            Descripcion = "Agenda personalizada de tapa dura",
            Precio = 19.99m,
            Stock = 12,
            SKU = "AGD-001"
        };
    }
