using DkAssist.Domain.Interfaces;
using DkAssist.Domain.Models;
using DkAssist.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DkAssist.Infrastructure.Repositories
{
    /// <summary>
    /// Implementación de <see cref="IClienteRepository"/> sobre Entity Framework Core.
    /// </summary>
    public class ClienteRepository(DkAssistDbContext context) : IClienteRepository
    {
        /// <inheritdoc/>
        public async Task<List<Cliente>> ObtenerTodosAsync() =>
            await context.Clientes.AsNoTracking().ToListAsync().ConfigureAwait(false);

        /// <inheritdoc/>
        public async Task<Cliente?> ObtenerPorIdAsync(int id) =>
            await context.Clientes.FirstOrDefaultAsync(cliente => cliente.Id == id).ConfigureAwait(false);

        /// <inheritdoc/>
        public async Task AgregarAsync(Cliente cliente)
        {
            context.Clientes.Add(cliente);
            await context.SaveChangesAsync().ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task ActualizarAsync(Cliente cliente)
        {
            var existing = await context.Clientes.FirstOrDefaultAsync(item => item.Id == cliente.Id).ConfigureAwait(false);
            if (existing is null) return;

            context.Entry(existing).CurrentValues.SetValues(cliente);
            context.Entry(existing).Property(item => item.NegocioId).IsModified = false;
            await context.SaveChangesAsync().ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public async Task EliminarAsync(int id)
        {
            var entity = await context.Clientes.FirstOrDefaultAsync(cliente => cliente.Id == id).ConfigureAwait(false);
            if (entity is null) return;

            context.Clientes.Remove(entity);
            await context.SaveChangesAsync().ConfigureAwait(false);
        }
    }
}
