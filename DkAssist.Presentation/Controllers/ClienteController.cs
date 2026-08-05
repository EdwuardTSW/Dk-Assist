using DkAssist.Application.Services;
using DkAssist.Domain.Models;
using DkAssist.Presentation.Models;
using DkAssist.Presentation.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DkAssist.Presentation.Authorization;
using Microsoft.EntityFrameworkCore;

namespace DkAssist.Presentation.Controllers
{
    /// <summary>
    /// Endpoints CRUD para el módulo Clientes.
    /// </summary>
    [Authorize(Policy = DkPolicies.Empleado)]
    public class ClienteController(ClienteService service, BusinessTimeService businessTimeService) : Controller
    {
        /// <summary>Lista todos los clientes.</summary>
        public async Task<IActionResult> Index()
        {
            var clientes = await service.ObtenerTodosAsync();
            return View(clientes.Select(ToViewModel).ToList());
        }

        /// <summary>Detalle de un cliente.</summary>
        public async Task<IActionResult> Details(int id)
        {
            var cliente = await service.ObtenerPorIdAsync(id);
            if (cliente is null) return NotFound();

            return View(ToViewModel(cliente));
        }

        /// <summary>Formulario de creación.</summary>
        public IActionResult Create() => View(new ClienteViewModel());

        /// <summary>Crea un cliente.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteViewModel viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);

            await service.AgregarAsync(ToEntity(viewModel, DateTime.UtcNow));
            TempData["Success"] = "Cliente creado correctamente";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> QuickCreate(QuickCreateClienteViewModel viewModel)
        {
            if (!HasValidTenant()) return Forbid();
            var form = await Request.ReadFormAsync();
            if (form.ContainsKey(nameof(ITenantEntity.NegocioId)))
            {
                ModelState.AddModelError(string.Empty, "El negocio se determina desde la sesión actual.");
            }
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            var cliente = ToEntity(viewModel, DateTime.UtcNow);
            await service.AgregarAsync(cliente);
            return Json(new { cliente.Id, cliente.Nombre, Text = cliente.Nombre });
        }

        /// <summary>Formulario de edición.</summary>
        public async Task<IActionResult> Edit(int id)
        {
            var cliente = await service.ObtenerPorIdAsync(id);
            if (cliente is null) return NotFound();

            return View(ToViewModel(cliente));
        }

        /// <summary>Actualiza un cliente.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClienteViewModel viewModel)
        {
            if (id != viewModel.Id) return BadRequest();
            if (!ModelState.IsValid) return View(viewModel);

            var existingCliente = await service.ObtenerPorIdAsync(id);
            if (existingCliente is null) return NotFound();

            await service.ActualizarAsync(ToEntity(viewModel, existingCliente.FechaRegistro, viewModel.Id));
            TempData["Success"] = "Cliente actualizado correctamente";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>Confirmación de eliminación.</summary>
        public async Task<IActionResult> Delete(int id)
        {
            var cliente = await service.ObtenerPorIdAsync(id);
            if (cliente is null) return NotFound();

            return View(ToViewModel(cliente));
        }

        /// <summary>Elimina un cliente.</summary>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await service.EliminarAsync(id);
                TempData["Success"] = "Cliente eliminado correctamente";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "No se puede eliminar este cliente porque tiene pedidos o cotizaciones asociadas.";
            }

            return RedirectToAction(nameof(Index));
        }

        private ClienteViewModel ToViewModel(Cliente cliente) => new()
        {
            Id = cliente.Id,
            Nombre = cliente.Nombre,
            Telefono = cliente.Telefono,
            Email = cliente.Email,
            Direccion = cliente.Direccion,
            FechaRegistro = businessTimeService.ToBusinessTime(cliente.FechaRegistro)
        };

        private bool HasValidTenant() => int.TryParse(User.FindFirst("NegocioId")?.Value, out var negocioId) && negocioId > 0;

        private static Cliente ToEntity(ClienteInputViewModel viewModel, DateTime fechaRegistro, int id = 0) => new()
        {
            Id = id,
            Nombre = viewModel.Nombre,
            Telefono = viewModel.Telefono,
            Email = viewModel.Email,
            Direccion = viewModel.Direccion,
            FechaRegistro = fechaRegistro
        };
    }
}
