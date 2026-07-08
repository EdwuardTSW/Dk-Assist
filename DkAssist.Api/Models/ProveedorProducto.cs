namespace DkAssist.Api.Models;

/// <summary>
/// Producto normalizado desde un catálogo externo de proveedor.
/// </summary>
public sealed class ProveedorProducto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Image { get; set; } = string.Empty;

    public string Source { get; set; } = string.Empty;
}
