using EquipaObra.Dtos;
using EquipaObra.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace EquipaObra.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportesController : ControllerBase
{
    private readonly IReporteService _servicio;
    public ReportesController(IReporteService servicio) => _servicio = servicio;

    [HttpGet("categorias")]
    public async Task<ActionResult<IEnumerable<ResumenCategoriaDto>>> GetCategorias() =>
        Ok(await _servicio.CategoriasAsync());

    [HttpGet("marcas")]
    public async Task<ActionResult<IEnumerable<ReporteMarcaDto>>> GetMarcas() =>
        Ok(await _servicio.MarcasAsync());

    [HttpGet("indicadores")]
    public async Task<ActionResult<IndicadoresDto>> GetIndicadores() =>
        await _servicio.IndicadoresAsync();
}
