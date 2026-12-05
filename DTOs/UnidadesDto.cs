using System.ComponentModel.DataAnnotations;

namespace EquipaObra.Dtos;

public class UnidadesDto
{
    [Range(0, int.MaxValue, ErrorMessage = "Las unidades disponibles no pueden ser negativas.")]
    public int UnidadesDisponibles { get; set; }
}
