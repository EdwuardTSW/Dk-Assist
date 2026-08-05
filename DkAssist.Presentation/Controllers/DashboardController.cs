using DkAssist.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using DkAssist.Presentation.Authorization;

namespace DkAssist.Presentation.Controllers
{
    /// <summary>
    /// Presenta métricas principales del negocio.
    /// </summary>
    [Authorize(Policy = DkPolicies.Empleado)]
    public class DashboardController(DashboardService service) : Controller
    {
        /// <summary>Muestra el dashboard operativo.</summary>
        public async Task<IActionResult> Index()
        {
            var metrics = await service.ObtenerMetricasAsync();
            return View(metrics);
        }
    }
}
