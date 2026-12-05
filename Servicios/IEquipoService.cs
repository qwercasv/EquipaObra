using EquipaObra.Dtos;

namespace EquipaObra.Servicios;

public interface IEquipoService
{
    Task<IEnumerable<EquipoDto>> ListarAsync(int? idCategoria, int? idMarca, bool soloDestacados = false);
    Task<EquipoDto> ObtenerAsync(int id);
    Task<EquipoDto> CrearAsync(EquipoGuardarDto dto);
    Task ActualizarAsync(int id, EquipoGuardarDto dto);
    Task EliminarAsync(int id);
    Task AjustarUnidadesAsync(int id, int unidades);
}
