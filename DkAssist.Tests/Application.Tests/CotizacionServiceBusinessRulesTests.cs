using DkAssist.Application.Services;
using DkAssist.Domain.Interfaces;
using DkAssist.Domain.Models;
using Moq;

namespace DkAssist.Tests.Application.Tests;

public class CotizacionServiceBusinessRulesTests
{
    [Fact]
    public async Task AgregarAsync_FiltraItemsInvalidosYRecalculaElTotal()
    {
        // Arrange
        var cotizacion = new Cotizacion
        {
            Total = 999,
            Items =
            [
                new CotizacionItem
                {
                    ProductoId = 1,
                    Cantidad = 2,
                    PrecioUnitario = 150
                },
                new CotizacionItem
                {
                    ProductoId = 0,
                    Cantidad = 1,
                    PrecioUnitario = 100
                },
                new CotizacionItem
                {
                    ProductoId = 2,
                    Cantidad = 0,
                    PrecioUnitario = 100
                }
            ]
        };

        var repo = new Mock<ICotizacionRepository>();
        var service = new CotizacionService(repo.Object);

        // Act
        await service.AgregarAsync(cotizacion);

        // Assert
        Assert.Single(cotizacion.Items);
        Assert.Equal(300, cotizacion.Total);
        repo.Verify(
            repository => repository.AgregarAsync(cotizacion),
            Times.Once);
    }

    [Fact]
    public async Task ActualizarAsync_SinItemsValidos_DejaElTotalEnCero()
    {
        // Arrange
        var cotizacion = new Cotizacion
        {
            Total = 500,
            Items =
            [
                new CotizacionItem
                {
                    ProductoId = 0,
                    Cantidad = 1,
                    PrecioUnitario = 100
                },
                new CotizacionItem
                {
                    ProductoId = 3,
                    Cantidad = -1,
                    PrecioUnitario = 80
                }
            ]
        };

        var repo = new Mock<ICotizacionRepository>();
        var service = new CotizacionService(repo.Object);

        // Act
        await service.ActualizarAsync(cotizacion);

        // Assert
        Assert.Empty(cotizacion.Items);
        Assert.Equal(0, cotizacion.Total);
        repo.Verify(
            repository => repository.ActualizarAsync(cotizacion),
            Times.Once);
    }
}