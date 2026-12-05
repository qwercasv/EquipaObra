using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EquipaObra.Models;

public partial class Equipo
{
    public int Id { get; set; }

    public int IdCategoria { get; set; }

    public int IdMarca { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    [Range(10, 2000, ErrorMessage = "La tarifa diaria debe estar entre 10 y 2000.")]
    public decimal TarifaDiaria { get; set; }

    public decimal Garantia { get; set; }

    public int UnidadesDisponibles { get; set; }

    public bool RequiereOperador { get; set; }

    public string? Url { get; set; }

    public bool Destacado { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<AlquilerDetalle> AlquilerDetalles { get; set; } = new List<AlquilerDetalle>();

    public virtual CategoriaEquipo? IdCategoriaNavigation { get; set; }

    public virtual Marca? IdMarcaNavigation { get; set; }
}
