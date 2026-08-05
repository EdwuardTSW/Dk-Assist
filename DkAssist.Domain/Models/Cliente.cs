namespace DkAssist.Domain.Models
{
    /// <summary>
    /// Cliente registrado en el sistema.
    /// </summary>
    public class Cliente : ITenantEntity
    {
        public int Id { get; set; }
        public int NegocioId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    }
}
