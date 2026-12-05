using System.Linq.Expressions;
using EquipaObra.Dtos;
using EquipaObra.Models;

namespace EquipaObra.Mapeos;

public static class AlquilerMapeo
{
    public static readonly Expression<Func<Alquiler, AlquilerDto>> ADto = a => new AlquilerDto
    {
        Id = a.Id,
        Fecha = a.Fecha,
        ClienteRuc = a.ClienteRuc,
        RazonSocial = a.RazonSocial,
        Correo = a.Correo,
        Telefono = a.Telefono,
        DireccionObra = a.DireccionObra,
        FechaInicio = a.FechaInicio,
        Subtotal = a.Subtotal,
        GarantiaTotal = a.GarantiaTotal,
        Total = a.Total,
        Estado = a.Estado ?? "Activo",
        AlquilerDetalles = a.AlquilerDetalles.Select(d => new AlquilerDetalleDto
        {
            Id = d.Id,
            IdEquipo = d.IdEquipo,
            NombreEquipo = d.IdEquipoNavigation!.Nombre,
            Cantidad = d.Cantidad,
            Dias = d.Dias,
            TarifaDiaria = d.TarifaDiaria,
            Descuento = d.Descuento,
            Subtotal = d.Subtotal
        }).ToList()
    };
}
