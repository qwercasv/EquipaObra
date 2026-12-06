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
    [ProducesResponseType(typeof(AlquilerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlquilerDto>> GetAlquiler(int id) =>
        await _servicio.ObtenerAsync(id);

    [HttpPost]
    [ProducesResponseType(typeof(AlquilerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AlquilerDto>> PostAlquiler(AlquilerGuardarDto dto)
    {
        var creado = await _servicio.CrearAsync(dto);
        return CreatedAtAction(nameof(GetAlquiler), new { id = creado.Id }, creado);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Anular(int id)
    {
        await _servicio.AnularAsync(id);
        return NoContent();
    }

    [HttpPatch("{id:int}/devolucion")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Devolver(int id)
    {
        await _servicio.DevolverAsync(id);
        return NoContent();
    }
}
