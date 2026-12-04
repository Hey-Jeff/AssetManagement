using AssetManagement.Core.Datos;
using AssetManagement.Web.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumenController(AssetManagementDbContext context) : ControllerBase
    {
        [HttpGet("activos-por-clase")]
        public async Task<ActionResult<IEnumerable<ActivosPorClaseDto>>> GetActivosPorClase()
        {
            var resultado = await context.Activos
                .Include(a => a.Clase)
                .GroupBy(a => a.Clase.DescripcionClase)
                .Select(g => new ActivosPorClaseDto
                {
                    Clase = g.Key,
                    Cantidad = g.Count(),
                    ValorAdquisicionTotal = g.Sum(a => a.ValorAdquisicion),
                    ValorNetoTotal = g.Sum(a => a.ValorAdquisicion)
                })
                .ToListAsync();

            return Ok(resultado);
        }

        [HttpGet("total-adquisicion")]
        public async Task<ActionResult<decimal>> GetTotalAdquisicion()
        {
            var total = await context.Activos.SumAsync(a => (decimal?)a.ValorAdquisicion) ?? 0;
            return Ok(total);
        }

        [HttpGet("total-neto")]
        public async Task<ActionResult<decimal>> GetTotalNeto()
        {
            var total = await context.Activos.SumAsync(a => (decimal?)a.ValorAdquisicion) ?? 0;
            return Ok(total);
        }

        [HttpGet("/api/activos")]
        public async Task<ActionResult<IEnumerable<ActivoResumenDto>>> GetActivos()
        {
            var activos = await context.Activos
                .Include(a => a.Clase)
                .Include(a => a.Duenno)
                .Include(a => a.Estado)
                .Select(a => new ActivoResumenDto
                {
                    IdActivo = a.IdActivo,
                    DescripcionActivo = a.DescripcionActivo,
                    Clase = a.Clase.DescripcionClase,
                    Responsable = a.Duenno.Nombre,
                    Estado = a.Estado.DescripcionEstado,
                    ValorAdquisicion = a.ValorAdquisicion,
                    ValorNeto = a.ValorAdquisicion
                })
                .ToListAsync();

            return Ok(activos);
        }
    }
}