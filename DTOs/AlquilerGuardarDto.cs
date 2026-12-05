using System.ComponentModel.DataAnnotations;

namespace EquipaObra.Dtos;

public class AlquilerGuardarDto
{
    [Required, RegularExpression(@"^(10|20)\d{9}$", ErrorMessage = "El RUC debe tener 11 dígitos y empezar con 10 o 20.")]
    public string ClienteRuc { get; set; } = string.Empty;
    [Required, StringLength(150)]
    public string RazonSocial { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(100)]
    public string Correo { get; set; } = string.Empty;
    [Required, StringLength(20)]
    public string Telefono { get; set; } = string.Empty;
    [Required, StringLength(200)]
    public string DireccionObra { get; set; } = string.Empty;
    [Required]
    public DateTime FechaInicio { get; set; }
    [Required, MinLength(1, ErrorMessage = "Debe incluir al menos un equipo.")]
    public List<AlquilerDetalleGuardarDto> AlquilerDetalles { get; set; } = new();
}

public class AlquilerDetalleGuardarDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Debe indicar un equipo válido.")]
    public int IdEquipo { get; set; }
    [Range(1, 10, ErrorMessage = "La cantidad debe estar entre 1 y 10.")]
    public int Cantidad { get; set; }
    [Range(1, 30, ErrorMessage = "Los días deben estar entre 1 y 30.")]
    public int Dias { get; set; }
}
