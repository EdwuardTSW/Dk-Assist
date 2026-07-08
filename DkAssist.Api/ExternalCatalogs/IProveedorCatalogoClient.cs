namespace DkAssist.Api.ExternalCatalogs;

/// <summary>
/// Contrato para consultar catálogos REST de proveedores externos.
/// </summary>
public interface IProveedorCatalogoClient
{
    string Key { get; }

    string Name { get; }

    string BaseUrl { get; }

    Task<ProveedorCatalogoResult> ObtenerProductosAsync(CancellationToken cancellationToken = default);
}
