namespace DkAssist.Domain.Models
{
    /// <summary>
    /// Línea de producto incluida en un pedido.
    /// </summary>
    public class PedidoItem : ITenantEntity
    {
        public int Id { get; set; }
        public int NegocioId { get; set; }
        public int PedidoId { get; set; }
        public Pedido? Pedido { get; set; }
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal => Cantidad * PrecioUnitario;
    }
}
