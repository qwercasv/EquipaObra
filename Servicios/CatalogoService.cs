using EquipaObra.Data;
using EquipaObra.Dtos;
using Microsoft.EntityFrameworkCore;

namespace EquipaObra.Servicios;

public class CatalogoService : ICatalogoService
{
    private readonly EquipaObraDbContext _context;
    public CatalogoService(EquipaObraDbContext context) => _context = context;

    public async Task<IEnumerable<CategoriaDto>> CategoriasAsync() =>
        await _context.CategoriaEquipos.AsNoTracking()
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaDto { Id = c.Id, Nombre = c.Nombre })
            .ToListAsync();

    public async Task<IEnumerable<MarcaDto>> MarcasAsync() =>
        await _context.Marcas.AsNoTracking()
            .OrderBy(m => m.Nombre)
            .Select(m => new MarcaDto { Id = m.Id, Nombre = m.Nombre, PaisOrigen = m.PaisOrigen })
            .ToListAsync();
}
