using EquipaObra.Data;
using EquipaObra.Dtos;
using EquipaObra.Errores;
using EquipaObra.Mapeos;
using EquipaObra.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipaObra.Servicios;

public class EquipoService : IEquipoService
{
    private readonly EquipaObraDbContext _context;
    public EquipoService(EquipaObraDbContext context) => _context = context;

    public async Task<IEnumerable<EquipoDto>> ListarAsync(int? idCategoria, int? idMarca, bool soloDestacados = false)
    {
        var consulta = _context.Equipos.AsNoTracking().Where(e => e.Activo);
        if (idCategoria.HasValue) consulta = consulta.Where(e => e.IdCategoria == idCategoria.Value);
        if (idMarca.HasValue) consulta = consulta.Where(e => e.IdMarca == idMarca.Value);
        if (soloDestacados) consulta = consulta.Where(e => e.Destacado);
        return await consulta.OrderBy(e => e.Nombre).Select(EquipoMapeo.ADto).ToListAsync();
    }

    public async Task<EquipoDto> ObtenerAsync(int id)
    {
        var equipo = await _context.Equipos.AsNoTracking()
            .Where(e => e.Id == id).Select(EquipoMapeo.ADto).FirstOrDefaultAsync();
        return equipo ?? throw new RecursoNoEncontradoException($"No existe el equipo con id {id}.");
    }

    public async Task<EquipoDto> CrearAsync(EquipoGuardarDto dto)
    {
        await ValidarReferenciasAsync(dto);
        var equipo = new Equipo();
        dto.CopiarA(equipo);
        _context.Equipos.Add(equipo);
        await _context.SaveChangesAsync();
        return await ObtenerAsync(equipo.Id);
    }

    public async Task ActualizarAsync(int id, EquipoGuardarDto dto)
    {
        var equipo = await _context.Equipos.FindAsync(id)
            ?? throw new RecursoNoEncontradoException($"No existe el equipo con id {id}.");
        await ValidarReferenciasAsync(dto);
        dto.CopiarA(equipo);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        var equipo = await _context.Equipos.FindAsync(id)
            ?? throw new RecursoNoEncontradoException($"No existe el equipo con id {id}.");
        if (await _context.AlquilerDetalles.AnyAsync(d => d.IdEquipo == id))
            throw new ReglaNegocioException("No se puede eliminar un equipo que ya tiene alquileres. Desactívelo.");
        _context.Equipos.Remove(equipo);
        await _context.SaveChangesAsync();
    }

    public async Task AjustarUnidadesAsync(int id, int unidades)
    {
        if (unidades < 0) throw new ReglaNegocioException("Las unidades disponibles no pueden ser negativas.");
        var equipo = await _context.Equipos.FindAsync(id)
            ?? throw new RecursoNoEncontradoException($"No existe el equipo con id {id}.");
        equipo.UnidadesDisponibles = unidades;
        await _context.SaveChangesAsync();
    }

    private async Task ValidarReferenciasAsync(EquipoGuardarDto dto)
    {
        if (!await _context.CategoriaEquipos.AnyAsync(c => c.Id == dto.IdCategoria))
            throw new ReglaNegocioException($"La categoría {dto.IdCategoria} no existe.");
        if (!await _context.Marcas.AnyAsync(m => m.Id == dto.IdMarca))
            throw new ReglaNegocioException($"La marca {dto.IdMarca} no existe.");
        if (dto.Garantia < 0) throw new ReglaNegocioException("La garantía no puede ser negativa.");
    }
}
