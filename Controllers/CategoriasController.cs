using EquipaObra.Dtos;
using EquipaObra.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace EquipaObra.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriasController : ControllerBase
{
    private readonly ICatalogoService _servicio;
    public CategoriasController(ICatalogoService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetCategorias() =>
        Ok(await _servicio.CategoriasAsync());
}
