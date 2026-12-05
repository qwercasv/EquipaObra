using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EquipaObra.Models;

public partial class Alquiler
{
    public int Id { get; set; }

    public DateTime Fecha { get; set; }

    [Required(ErrorMessage = "El RUC es obligatorio.")]
    [RegularExpression(@"^(10|20)\d{9}$", ErrorMessage = "El RUC debe tener 11 dígitos y empezar con 10 o 20.")]
    public string ClienteRuc { get; set; } = null!;

    public string RazonSocial { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string DireccionObra { get; set; } = null!;

    public DateTime FechaInicio { get; set; }

    public decimal Subtotal { get; set; }

    public decimal GarantiaTotal { get; set; }

    public decimal Total { get; set; }

    public string? Estado { get; set; }

    public virtual ICollection<AlquilerDetalle> AlquilerDetalles { get; set; } = new List<AlquilerDetalle>();
}
