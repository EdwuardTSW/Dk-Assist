using System.Text.Json;
using DkAssist.Api.Models;
using Microsoft.Extensions.Logging;

namespace DkAssist.Api.ExternalCatalogs;

/// <summary>
/// Cliente REST para https://fakestoreapi.com/.
/// </summary>
public sealed class FakeStoreCatalogClient(HttpClient httpClient, ILogger<FakeStoreCatalogClient> logger) : IProveedorCatalogoClient
{
    private const string FallbackMessage = "No se pudo actualizar FakeStore en este momento.";

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public string Key => "fakestore";

    public string Name => "FakeStore API";

    public string BaseUrl => "https://fakestoreapi.com/";

    public async Task<ProveedorCatalogoResult> ObtenerProductosAsync(CancellationToken cancellationToken = default)
    {
        for (var attempt = 1; attempt <= 2; attempt++)
        {
            try
            {
                using var response = await httpClient.GetAsync("products", cancellationToken).ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("FakeStore API respondio {StatusCode} en intento {Attempt}", response.StatusCode, attempt);
                    continue;
                }

                await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                var productos = await JsonSerializer.DeserializeAsync<List<ProveedorProducto>>(stream, JsonOptions, cancellationToken).ConfigureAwait(false) ?? [];

                foreach (var producto in productos)
                {
                    producto.Source = Name;
                }

                return Exito(productos);
            }
            catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning("Timeout consultando FakeStore API en intento {Attempt}", attempt);
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(ex, "Error consultando FakeStore API en intento {Attempt}", attempt);
            }
            catch (JsonException ex)
            {
                logger.LogWarning(ex, "Respuesta invalida de FakeStore API");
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
        Productos = FallbackCatalogProducts.FakeStore(),
        UsandoFallback = true,
        MensajeError = $"{FallbackMessage} Se muestra una selección guardada."
    };
}
