using DkAssist.Application.Services;
using DkAssist.Domain.Interfaces;
using DkAssist.Domain.Models;
using Moq;

namespace DkAssist.Tests.Application.Tests;

public class PagoServiceBusinessRulesTests
{
    [Fact]
    public async Task AgregarAsync_PagoCompleto_MarcaElPedidoComoPagado()
    {
        // Arrange
        var pedido = new Pedido
        {
            Id = 1,
            Total = 100,
            Estado = "Pendiente"
        };

        var pago = new Pago
        {
            PedidoId = 1,
            Monto = 100
        };

        var pagoRepo = new Mock<IPagoRepository>();
        var pedidoRepo = new Mock<IPedidoRepository>();

        pedidoRepo
            .Setup(repo => repo.ObtenerPorIdAsync(1))
            .ReturnsAsync(pedido);

        pagoRepo
            .Setup(repo => repo.ObtenerPorPedidoIdAsync(1))
            .ReturnsAsync(
            [
                new Pago { PedidoId = 1, Monto = 100 }
            ]);

        var service = new PagoService(pagoRepo.Object, pedidoRepo.Object);

        // Act
        await service.AgregarAsync(pago);

        // Assert
        Assert.Equal("Pagado", pedido.Estado);
        pagoRepo.Verify(repo => repo.AgregarAsync(pago), Times.Once);
        pedidoRepo.Verify(repo => repo.ActualizarAsync(pedido), Times.Once);
    }

    [Fact]
    public async Task AgregarAsync_PagoParcial_ConservaElPedidoPendiente()
    {
        // Arrange
        var pedido = new Pedido
        {
            Id = 1,
            Total = 100,
            Estado = "Pendiente"
        };

        var pago = new Pago
        {
            PedidoId = 1,
            Monto = 80
        };

        var pagoRepo = new Mock<IPagoRepository>();
        var pedidoRepo = new Mock<IPedidoRepository>();

        pedidoRepo
            .Setup(repo => repo.ObtenerPorIdAsync(1))
            .ReturnsAsync(pedido);

        pagoRepo
            .Setup(repo => repo.ObtenerPorPedidoIdAsync(1))
            .ReturnsAsync(
            [
                new Pago { PedidoId = 1, Monto = 80 }
            ]);

        var service = new PagoService(pagoRepo.Object, pedidoRepo.Object);

        // Act
        await service.AgregarAsync(pago);

        // Assert
        Assert.Equal("Pendiente", pedido.Estado);
        pagoRepo.Verify(repo => repo.AgregarAsync(pago), Times.Once);
        pedidoRepo.Verify(
            repo => repo.ActualizarAsync(It.IsAny<Pedido>()),
            Times.Never);
    }
}