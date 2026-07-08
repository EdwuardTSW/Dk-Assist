using System.Text.Json;
using DkAssist.Api.Models;
using Microsoft.Extensions.Logging;

namespace DkAssist.Api.ExternalCatalogs;

/// <summary>
/// Cliente REST para https://dummyjson.com/.
/// </summary>
public sealed class DummyJsonCatalogClient(HttpClient httpClient, ILogger<DummyJsonCatalogClient> logger) : IProveedorCatalogoClient
{
    private const string FallbackMessage = "No se pudo actualizar DummyJSON en este momento.";

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public string Key => "dummyjson";

    public string Name => "DummyJSON";

    public string BaseUrl => "https://dummyjson.com/";

    public async Task<ProveedorCatalogoResult> ObtenerProductosAsync(CancellationToken cancellationToken = default)
    {
        for (var attempt = 1; attempt <= 2; attempt++)
        {
            try
            {
                using var response = await httpClient.GetAsync("products", cancellationToken).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("DummyJSON respondio {StatusCode} en intento {Attempt}", response.StatusCode, attempt);
                    continue;
                }

                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                var payload = await JsonSerializer.DeserializeAsync<DummyJsonProductsResponse>(stream, JsonOptions, cancellationToken).ConfigureAwait(false);
                var productos = payload?.Products.Select(p => new ProveedorProducto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Price = p.Price,
                    Description = p.Description,
                    Category = p.Category,
                    Image = p.Thumbnail,
                    Source = Name
                }).ToList() ?? [];

                return Exito(productos);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning("Timeout consultando DummyJSON en intento {Attempt}", attempt);
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(ex, "Error consultando DummyJSON en intento {Attempt}", attempt);
            }
            catch (JsonException ex)
            {
                logger.LogWarning(ex, "Respuesta invalida de DummyJSON");
                break;
            }
        }

        return Fallo();
    }

    private ProveedorCatalogoResult Exito(List<ProveedorProducto> productos) => new()
    {
        ProviderKey = Key,
        ProviderName = Name,
        ProviderUrl = BaseUrl,
        Productos = productos
    };

    private ProveedorCatalogoResult Fallo() => new()
    {
        ProviderKey = Key,
        ProviderName = Name,
        ProviderUrl = BaseUrl,
        Productos = FallbackCatalogProducts.DummyJson(),
        UsandoFallback = true,
        MensajeError = $"{FallbackMessage} Se muestra una selección guardada."
    };

    private sealed class DummyJsonProductsResponse
    {
        public List<DummyJsonProduct> Products { get; set; } = [];
    }

    private sealed class DummyJsonProduct
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;

        public string Thumbnail { get; set; } = string.Empty;
    }
}
