using EquipaObra.Dtos;
using EquipaObra.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace EquipaObra.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AlquileresController : ControllerBase
{
    private readonly IAlquilerService _servicio;
    public AlquileresController(IAlquilerService servicio) => _servicio = servicio;

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlquilerDto>> GetAlquiler(int id) =>
        await _servicio.ObtenerAsync(id);

    [HttpPost]
    public async Task<ActionResult<AlquilerDto>> PostAlquiler(AlquilerGuardarDto dto)
    {
        var creado = await _servicio.CrearAsync(dto);
        return CreatedAtAction(nameof(GetAlquiler), new { id = creado.Id }, creado);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Anular(int id)
    {
        await _servicio.AnularAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/devolucion")]
    public async Task<IActionResult> Devolver(int id)
    {
        await _servicio.DevolverAsync(id);
        return NoContent();
    }
}
