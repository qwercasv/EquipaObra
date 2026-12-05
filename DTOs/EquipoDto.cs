namespace EquipaObra.Dtos;

public class EquipoDto
{
    public int Id { get; set; }
    public int IdCategoria { get; set; }
    public int IdMarca { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal TarifaDiaria { get; set; }
    public decimal Garantia { get; set; }
    public int UnidadesDisponibles { get; set; }
    public bool RequiereOperador { get; set; }
    public string? Url { get; set; }
    public bool Destacado { get; set; }
    public bool Activo { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
}
