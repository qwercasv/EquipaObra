using EquipaObra.Dtos;

namespace EquipaObra.Servicios;

public interface ICatalogoService
{
    Task<IEnumerable<CategoriaDto>> CategoriasAsync();
    Task<IEnumerable<MarcaDto>> MarcasAsync();
}
