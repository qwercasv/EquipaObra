using System.Linq.Expressions;
using EquipaObra.Dtos;
using EquipaObra.Models;

namespace EquipaObra.Mapeos;

public static class EquipoMapeo
{
    public static readonly Expression<Func<Equipo, EquipoDto>> ADto = e => new EquipoDto
    {
        Id = e.Id,
        IdCategoria = e.IdCategoria,
        IdMarca = e.IdMarca,
        Codigo = e.Codigo,
        Nombre = e.Nombre,
        Descripcion = e.Descripcion,
        TarifaDiaria = e.TarifaDiaria,
        Garantia = e.Garantia,
        UnidadesDisponibles = e.UnidadesDisponibles,
        RequiereOperador = e.RequiereOperador,
        Url = e.Url,
        Destacado = e.Destacado,
        Activo = e.Activo,
        Categoria = e.IdCategoriaNavigation!.Nombre,
        Marca = e.IdMarcaNavigation!.Nombre
    };

    public static void CopiarA(this EquipoGuardarDto dto, Equipo equipo)
    {
        equipo.IdCategoria = dto.IdCategoria;
        equipo.IdMarca = dto.IdMarca;
        equipo.Codigo = dto.Codigo.Trim();
        equipo.Nombre = dto.Nombre.Trim();
        equipo.Descripcion = dto.Descripcion;
        equipo.TarifaDiaria = dto.TarifaDiaria;
        equipo.Garantia = dto.Garantia;
        equipo.UnidadesDisponibles = dto.UnidadesDisponibles;
        equipo.RequiereOperador = dto.RequiereOperador;
        equipo.Url = dto.Url;
        equipo.Destacado = dto.Destacado;
        equipo.Activo = dto.Activo;
    }
}
