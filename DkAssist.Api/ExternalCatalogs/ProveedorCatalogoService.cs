namespace DkAssist.Api.ExternalCatalogs;

/// <summary>
/// Orquesta los catálogos externos disponibles para proveedores.
/// </summary>
public sealed class ProveedorCatalogoService(IEnumerable<IProveedorCatalogoClient> clients)
{
    private readonly IReadOnlyList<IProveedorCatalogoClient> clients = clients.ToList();

    public IReadOnlyList<IProveedorCatalogoClient> ObtenerCatalogos() => clients;

    public Task<ProveedorCatalogoResult> ObtenerProductosAsync(string? providerKey, CancellationToken cancellationToken = default)
    {
        var selected = clients.FirstOrDefault(c => string.Equals(c.Key, providerKey, StringComparison.OrdinalIgnoreCase))
            ?? clients.First();

        return selected.ObtenerProductosAsync(cancellationToken);
    }
}
