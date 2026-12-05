using EquipaObra.Dtos;

namespace EquipaObra.Servicios;

public interface IAlquilerService
{
    Task<AlquilerDto> ObtenerAsync(int id);
    Task<AlquilerDto> CrearAsync(AlquilerGuardarDto dto);
    Task DevolverAsync(int id);
    Task AnularAsync(int id);
}
