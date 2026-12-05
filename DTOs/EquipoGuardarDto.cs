using System.ComponentModel.DataAnnotations;

namespace EquipaObra.Dtos;

public class EquipoGuardarDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una categoría válida.")]
    public int IdCategoria { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar una marca válida.")]
    public int IdMarca { get; set; }
    [Required, StringLength(50, MinimumLength = 2)]
    public string Codigo { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 3)]
    public string Nombre { get; set; } = string.Empty;
    [StringLength(255)]
    public string? Descripcion { get; set; }
    [Range(typeof(decimal), "10", "2000", ErrorMessage = "La tarifa diaria debe estar entre 10 y 2000.")]
    public decimal TarifaDiaria { get; set; }
    [Range(typeof(decimal), "0", "9999999", ErrorMessage = "La garantía no puede ser negativa.")]
    public decimal Garantia { get; set; }
    [Range(0, int.MaxValue)]
    public int UnidadesDisponibles { get; set; }
    public bool RequiereOperador { get; set; }
    [StringLength(255)]
    public string? Url { get; set; }
    public bool Destacado { get; set; }
    public bool Activo { get; set; } = true;
}
