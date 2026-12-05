using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EquipaObra.Models;

public partial class AlquilerDetalle
{
    public int Id { get; set; }

    public int IdAlquiler { get; set; }

    public int IdEquipo { get; set; }

    [Range(1, 10, ErrorMessage = "La cantidad pedida debe estar entre 1 y 10 unidades.")]
    public int Cantidad { get; set; }

    [Range(1, 30, ErrorMessage = "El alquiler debe ser de 1 a 30 días.")]
    public int Dias { get; set; }

    public decimal TarifaDiaria { get; set; }

    public decimal Descuento { get; set; }

    public decimal Subtotal { get; set; }

    public virtual Alquiler? IdAlquilerNavigation { get; set; }

    public virtual Equipo? IdEquipoNavigation { get; set; }
}
