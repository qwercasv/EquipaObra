using EquipaObra.Dtos;

namespace EquipaObra.Servicios;

public interface IReporteService
{
    Task<IEnumerable<ResumenCategoriaDto>> CategoriasAsync();
    Task<IEnumerable<ReporteMarcaDto>> MarcasAsync();
    Task<IndicadoresDto> IndicadoresAsync();
}
