using System.Net;
using DkAssist.Api.ExternalCatalogs;
using Microsoft.Extensions.Logging.Abstractions;

namespace DkAssist.Tests.Presentation.Tests;

public class ProveedorCatalogoClientTests
{
    [Fact]
    public async Task FakeStore_ObtenerProductosAsync_CuandoRespondeOk_DevuelveProductosNormalizados()
    {
        var handler = new SecuenciaHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                [{"id":1,"title":"Playera","price":199.5,"description":"Algodon","category":"ropa","image":"img.png"}]
                """)
            });
        var client = CrearFakeStoreClient(handler);

        var result = await client.ObtenerProductosAsync();

        Assert.False(result.UsandoFallback);
        Assert.Single(result.Productos);
        Assert.Equal("FakeStore API", result.Productos[0].Source);
        Assert.Equal(1, handler.Intentos);
    }

    [Fact]
    public async Task FakeStore_ObtenerProductosAsync_CuandoFalla_DevuelveFallbackVacio()
    {
        var handler = new SecuenciaHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable),
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        var client = CrearFakeStoreClient(handler);

        var result = await client.ObtenerProductosAsync();

        Assert.True(result.UsandoFallback);
        Assert.NotEmpty(result.Productos);
        Assert.Equal("No se pudo actualizar FakeStore en este momento. Se muestra una selección guardada.", result.MensajeError);
        Assert.Equal(2, handler.Intentos);
    }

    [Fact]
    public async Task DummyJson_ObtenerProductosAsync_CuandoRespondeOk_DevuelveProductosNormalizados()
    {
        var handler = new SecuenciaHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""
                {"products":[{"id":7,"title":"Audifonos","price":89.99,"description":"Bluetooth","category":"electronics","thumbnail":"thumb.png"}]}
                """)
            });
        var client = CrearDummyJsonClient(handler);

        var result = await client.ObtenerProductosAsync();

        Assert.False(result.UsandoFallback);
        var producto = Assert.Single(result.Productos);
        Assert.Equal("DummyJSON", producto.Source);
        Assert.Equal("thumb.png", producto.Image);
    }

    private static FakeStoreCatalogClient CrearFakeStoreClient(HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://fakestoreapi.com")
        };

        return new FakeStoreCatalogClient(httpClient, NullLogger<FakeStoreCatalogClient>.Instance);
    }

    private static DummyJsonCatalogClient CrearDummyJsonClient(HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://dummyjson.com")
        };

        return new DummyJsonCatalogClient(httpClient, NullLogger<DummyJsonCatalogClient>.Instance);
    }

    private sealed class SecuenciaHttpMessageHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
    {
        private int index;

        public int Intentos { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Intentos++;
            var response = responses[Math.Min(index, responses.Length - 1)];
            index++;
            return Task.FromResult(response);
        }
    }
}
