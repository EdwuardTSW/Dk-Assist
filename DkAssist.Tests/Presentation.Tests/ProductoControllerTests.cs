using DkAssist.Application.Services;
using DkAssist.Domain.Interfaces;
using DkAssist.Presentation.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace DkAssist.Tests.Presentation.Tests;

public class ProductoControllerTests
{
    private const string MensajeSeguro = "No se puede eliminar este producto porque tiene movimientos, pedidos o cotizaciones asociados. Puedes conservarlo para mantener el historial.";

    [Fact]
    public async Task DeleteConfirmed_ConDependencias_MuestraMensajeSeguroYNoElimina()
    {
        var repo = new Mock<IProductoRepository>();
        repo.Setup(item => item.TieneDependenciasAsync(7)).ReturnsAsync(true);
        var controller = CrearController(repo.Object);

        var result = await controller.DeleteConfirmed(7);

        var redirect = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirect.ActionName);
        Assert.Equal(MensajeSeguro, controller.TempData["Error"]);
        repo.Verify(item => item.EliminarAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DeleteConfirmed_ConCarreraDeBaseDeDatos_MuestraMensajeSeguroSinDetalleTecnico()
    {
        var repo = new Mock<IProductoRepository>();
        repo.Setup(item => item.TieneDependenciasAsync(7)).ReturnsAsync(false);
        repo.Setup(item => item.EliminarAsync(7)).ThrowsAsync(new DbUpdateException("FK_MovimientosStock_Productos_ProductoId"));
        var controller = CrearController(repo.Object);

        var result = await controller.DeleteConfirmed(7);

        Assert.IsType<RedirectToActionResult>(result);
        var message = Assert.IsType<string>(controller.TempData["Error"]);
        Assert.Equal(MensajeSeguro, message);
        Assert.DoesNotContain("FK_", message);
        Assert.DoesNotContain("DbUpdateException", message);
    }

    private static ProductoController CrearController(IProductoRepository repository)
    {
        var environment = new Mock<IWebHostEnvironment>();
        var controller = new ProductoController(
            new ProductoService(repository),
            environment.Object,
            NullLogger<ProductoController>.Instance)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };

        return controller;
    }
}
