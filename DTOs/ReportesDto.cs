namespace EquipaObra.Dtos;

public class ResumenCategoriaDto
{
    public int IdCategoria { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public int CantidadEquipos { get; set; }
    public int UnidadesDisponibles { get; set; }
    public decimal TarifaDiariaPromedio { get; set; }
}

public class ReporteMarcaDto
{
    public int IdMarca { get; set; }
    public string Marca { get; set; } = string.Empty;
    public int UnidadesAlquiladas { get; set; }
    public decimal IngresosGenerados { get; set; }
}

public class IndicadoresDto
{
    public int EquiposActivos { get; set; }
    public int AlquileresRegistrados { get; set; }
    public int UnidadesAlquiladas { get; set; }
    public decimal MontoTotal { get; set; }
}
