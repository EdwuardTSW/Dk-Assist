using DkAssist.Domain.Models;
using DkAssist.Presentation.Services;

namespace DkAssist.Tests.Presentation.Tests;

public class CotizacionPdfServiceTests
{
    [Fact]
    public void Generar_CotizacionConItems_DevuelveDocumentoPdf()
    {
        // Arrange
        var cotizacion = new Cotizacion
        {
            Id = 4,
            Cliente = new Cliente { Nombre = "Erika" },
            Fecha = new DateTime(2026, 4, 20, 10, 0, 0, DateTimeKind.Utc),
            Notas = "Tiempo de entrega sujeto a paqueteria.",
            Items =
            [
                new CotizacionItem
                {
                    Producto = new Producto { Nombre = "Playera personalizada", Descripcion = "Diseno de catalogo" },
                    Cantidad = 1,
                    PrecioUnitario = 210m
                },
                new CotizacionItem
                {
                    Producto = new Producto { Nombre = "Playera 100% Cotton", Descripcion = "Kaki, Botella - Sin Diseno" },
                    Cantidad = 1,
                    PrecioUnitario = 120m
                }
            ]
        };
        cotizacion.Total = cotizacion.Items.Sum(i => i.Subtotal);
        var service = new CotizacionPdfService();

        // Act
        var pdf = service.Generar(cotizacion);

        // Assert
        Assert.True(pdf.Length > 1000);
        Assert.Equal((byte)'%', pdf[0]);
        Assert.Equal((byte)'P', pdf[1]);
        Assert.Equal((byte)'D', pdf[2]);
        Assert.Equal((byte)'F', pdf[3]);
    }
}
