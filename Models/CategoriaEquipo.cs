using System;
using System.Collections.Generic;

namespace EquipaObra.Models;

public partial class CategoriaEquipo
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Equipo> Equipos { get; set; } = new List<Equipo>();
}
