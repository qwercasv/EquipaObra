using EquipaObra.Dtos;
using EquipaObra.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace EquipaObra.Controllers;

[Route("api/[controller]")]
[ApiController]
public class EquiposController : ControllerBase
{
    private readonly IEquipoService _servicio;
    public EquiposController(IEquipoService servicio) => _servicio = servicio;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipoDto>>> GetEquipos(
        [FromQuery] int? idCategoria, [FromQuery] int? idMarca, [FromQuery] bool soloDestacados = false) =>
        Ok(await _servicio.ListarAsync(idCategoria, idMarca, soloDestacados));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EquipoDto>> GetEquipo(int id) =>
        await _servicio.ObtenerAsync(id);

    [HttpPost]
    public async Task<ActionResult<EquipoDto>> PostEquipo(EquipoGuardarDto dto)
    {
        var creado = await _servicio.CrearAsync(dto);
        return CreatedAtAction(nameof(GetEquipo), new { id = creado.Id }, creado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutEquipo(int id, EquipoGuardarDto dto)
    {
        await _servicio.ActualizarAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteEquipo(int id)
    {
        await _servicio.EliminarAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/unidades")]
    public async Task<IActionResult> PatchUnidades(int id, [FromBody] UnidadesDto dto)
    {
        await _servicio.AjustarUnidadesAsync(id, dto.UnidadesDisponibles);
        return NoContent();
    }
}
