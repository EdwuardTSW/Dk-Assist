using DkAssist.Application.Services;
using DkAssist.Domain.Interfaces;
using DkAssist.Domain.Models;
using Moq;

namespace DkAssist.Tests.Application.Tests;

public class MovimientoStockServiceBusinessRulesTests
{
    [Theory]
    [InlineData(MovimientoStockTipo.Entrada, 5, 15)]
    [InlineData(MovimientoStockTipo.Salida, 5, 5)]
    [InlineData(MovimientoStockTipo.Ajuste, 5, 5)]
    public async Task AgregarAsync_AplicaElTipoDeMovimientoAlStock(
        MovimientoStockTipo tipo,
        int cantidad,
        int stockEsperado)
    {
        // Arrange
        var producto = new Producto { Id = 1, Stock = 10 };
        var movimiento = new MovimientoStock
        {
            ProductoId = 1,
            Tipo = tipo,
            Cantidad = cantidad
        };

        var movimientoRepo = new Mock<IMovimientoStockRepository>();
        var productoRepo = new Mock<IProductoRepository>();

        productoRepo
            .Setup(repo => repo.ObtenerPorIdAsync(1))
            .ReturnsAsync(producto);

        var service = new MovimientoStockService(
            movimientoRepo.Object,
            productoRepo.Object);

        // Act
        await service.AgregarAsync(movimiento);

        // Assert
        Assert.Equal(stockEsperado, producto.Stock);
        productoRepo.Verify(repo => repo.ActualizarAsync(producto), Times.Once);
        movimientoRepo.Verify(repo => repo.AgregarAsync(movimiento), Times.Once);
    }

    [Fact]
    public async Task AgregarAsync_ProductoInexistente_LanzaExcepcionYNoGuardaMovimiento()
    {
        // Arrange
        var movimiento = new MovimientoStock
        {
            ProductoId = 99,
            Tipo = MovimientoStockTipo.Entrada,
            Cantidad = 5
        };

        var movimientoRepo = new Mock<IMovimientoStockRepository>();
        var productoRepo = new Mock<IProductoRepository>();

        productoRepo
            .Setup(repo => repo.ObtenerPorIdAsync(99))
            .ReturnsAsync((Producto?)null);

        var service = new MovimientoStockService(
            movimientoRepo.Object,
            productoRepo.Object);

        // Act y Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.AgregarAsync(movimiento));

        movimientoRepo.Verify(
            repo => repo.AgregarAsync(It.IsAny<MovimientoStock>()),
            Times.Never);
    }
}