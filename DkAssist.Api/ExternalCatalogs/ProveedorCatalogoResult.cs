using DkAssist.Api.Models;

namespace DkAssist.Api.ExternalCatalogs;

/// <summary>
/// Resultado de la consulta a un catálogo externo.
/// </summary>
public sealed class ProveedorCatalogoResult
{
    public string ProviderKey { get; init; } = string.Empty;

    public string ProviderName { get; init; } = string.Empty;

    public string ProviderUrl { get; init; } = string.Empty;

    public List<ProveedorProducto> Productos { get; init; } = [];

    public bool UsandoFallback { get; init; }

    public string? MensajeError { get; init; }
}
