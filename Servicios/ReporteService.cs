using EquipaObra.Data;
using EquipaObra.Dtos;
using Microsoft.EntityFrameworkCore;

namespace EquipaObra.Servicios;

public class ReporteService : IReporteService
{
    private readonly EquipaObraDbContext _context;
    public ReporteService(EquipaObraDbContext context) => _context = context;

    public async Task<IEnumerable<ResumenCategoriaDto>> CategoriasAsync() =>
        await _context.CategoriaEquipos.AsNoTracking()
            .OrderBy(c => c.Nombre)
            .Select(c => new ResumenCategoriaDto
            {
                IdCategoria = c.Id,
                Categoria = c.Nombre,
                CantidadEquipos = c.Equipos.Count,
                UnidadesDisponibles = c.Equipos.Sum(e => (int?)e.UnidadesDisponibles) ?? 0,
                TarifaDiariaPromedio = c.Equipos.Select(e => (decimal?)e.TarifaDiaria).Average() ?? 0m
            })
            .ToListAsync();

    public async Task<IEnumerable<ReporteMarcaDto>> MarcasAsync() =>
        await _context.Marcas.AsNoTracking()
            .OrderBy(m => m.Nombre)
            .Select(m => new ReporteMarcaDto
            {
                IdMarca = m.Id,
                Marca = m.Nombre,
                UnidadesAlquiladas = m.Equipos.SelectMany(e => e.AlquilerDetalles).Where(d => d.IdAlquilerNavigation!.Estado != "Anulado")
                    .Sum(d => (int?)d.Cantidad) ?? 0,
                IngresosGenerados = m.Equipos.SelectMany(e => e.AlquilerDetalles).Where(d => d.IdAlquilerNavigation!.Estado != "Anulado")
                    .Sum(d => (decimal?)d.Subtotal) ?? 0m
            })
            .ToListAsync();

    public async Task<IndicadoresDto> IndicadoresAsync()
    {
        var resultado = new IndicadoresDto
        {
            EquiposActivos = await _context.Equipos.CountAsync(e => e.Activo),
            AlquileresRegistrados = await _context.Alquileres.CountAsync(),
            UnidadesAlquiladas = await _context.AlquilerDetalles.Where(d => d.IdAlquilerNavigation!.Estado != "Anulado").SumAsync(d => (int?)d.Cantidad) ?? 0,
            MontoTotal = await _context.Alquileres.Where(a => a.Estado != "Anulado").SumAsync(a => (decimal?)a.Total) ?? 0m
        };
        return resultado;
    }
}
