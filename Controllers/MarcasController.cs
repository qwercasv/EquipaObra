using EquipaObra.Dtos;
using EquipaObra.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace EquipaObra.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MarcasController : ControllerBase
{
    private readonly ICatalogoService _servicio;
    public MarcasController(ICatalogoService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MarcaDto>>> GetMarcas() =>
        Ok(await _servicio.MarcasAsync());
}
