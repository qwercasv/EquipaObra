namespace EquipaObra.Dtos;

public class AlquilerDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string ClienteRuc { get; set; } = string.Empty;
    public string RazonSocial { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string DireccionObra { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public decimal Subtotal { get; set; }
    public decimal GarantiaTotal { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = string.Empty;
    public List<AlquilerDetalleDto> AlquilerDetalles { get; set; } = new();
}

public class AlquilerDetalleDto
{
    public int Id { get; set; }
    public int IdEquipo { get; set; }
    public string NombreEquipo { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public int Dias { get; set; }
    public decimal TarifaDiaria { get; set; }
    public decimal Descuento { get; set; }
    public decimal Subtotal { get; set; }
}

