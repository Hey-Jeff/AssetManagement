using AssetManagement.Web.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.Web.Controllers
{
    public class DashboardController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public DashboardController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> Index()
        {
            var client = _clientFactory.CreateClient("AssetApi");

            var totalAdquisicion = await client.GetFromJsonAsync<decimal>("api/resumen/total-adquisicion");
            var totalNeto = await client.GetFromJsonAsync<decimal>("api/resumen/total-neto");
            var activosPorClase = await client.GetFromJsonAsync<List<ActivosPorClaseDto>>("api/resumen/activos-por-clase") ?? new List<ActivosPorClaseDto>();
            var listaActivos = await client.GetFromJsonAsync<List<ActivoResumenDto>>("api/activos") ?? new List<ActivoResumenDto>();

            ViewBag.TotalAdquisicion = totalAdquisicion;
            ViewBag.TotalNeto = totalNeto;
            ViewBag.ActivosPorClase = activosPorClase;

            return View(listaActivos);
        }
    }
}