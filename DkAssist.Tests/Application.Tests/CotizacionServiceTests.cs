using DkAssist.Application.Services;
using DkAssist.Domain.Interfaces;
using DkAssist.Domain.Models;
using Moq;

namespace DkAssist.Tests.Application.Tests;

public class CotizacionServiceTests
{
    [Fact]
    public async Task AgregarAsync_ConItems_CalculaTotalAntesDePersistir()
    {
        // Arrange
        var repo = new Mock<ICotizacionRepository>();
        var cotizacion = new Cotizacion
        {
            ClienteId = 1,
            Items =
            [
                new CotizacionItem { ProductoId = 1, Cantidad = 3, PrecioUnitario = 7m },
                new CotizacionItem { ProductoId = 2, Cantidad = 2, PrecioUnitario = 4m }
            ]
        };
        var service = new CotizacionService(repo.Object);

        // Act
        await service.AgregarAsync(cotizacion);

        // Assert
        Assert.Equal(29m, cotizacion.Total);
        repo.Verify(r => r.AgregarAsync(cotizacion), Times.Once);
    }

    [Fact]
    public async Task CrearDesdePedidoAsync_CopiaClienteItemsNotasYCalculaTotal()
    {
        // Arrange
        Cotizacion? guardada = null;
        var repo = new Mock<ICotizacionRepository>();
        repo.Setup(r => r.AgregarAsync(It.IsAny<Cotizacion>()))
            .Callback<Cotizacion>(c =>
            {
                c.Id = 42;
                guardada = c;
            })
            .Returns(Task.CompletedTask);

        var pedido = new Pedido
        {
            Id = 7,
            ClienteId = 3,
            Notas = "Cliente requiere entrega en oficina.",
            Items =
            [
                new PedidoItem { ProductoId = 11, Cantidad = 2, PrecioUnitario = 150m },
                new PedidoItem { ProductoId = 12, Cantidad = 1, PrecioUnitario = 80m }
            ]
        };
        var service = new CotizacionService(repo.Object);

        // Act
        var cotizacion = await service.CrearDesdePedidoAsync(pedido);

        // Assert
        Assert.Same(guardada, cotizacion);
        Assert.Equal(42, cotizacion.Id);
        Assert.Equal(pedido.ClienteId, cotizacion.ClienteId);
        Assert.Equal("Vigente", cotizacion.Estado);
        Assert.Contains("pedido #7", cotizacion.Notas, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("Cliente requiere entrega en oficina.", cotizacion.Notas);
        Assert.Equal(2, cotizacion.Items.Count);
        Assert.Equal(380m, cotizacion.Total);
        Assert.Equal(11, cotizacion.Items[0].ProductoId);
        Assert.Equal(2, cotizacion.Items[0].Cantidad);
        Assert.Equal(150m, cotizacion.Items[0].PrecioUnitario);
        repo.Verify(r => r.AgregarAsync(It.IsAny<Cotizacion>()), Times.Once);
    }
}
