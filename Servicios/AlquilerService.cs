using EquipaObra.Data;
using EquipaObra.Dtos;
using EquipaObra.Errores;
using EquipaObra.Mapeos;
using EquipaObra.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipaObra.Servicios;

public class AlquilerService : IAlquilerService
{
    private readonly EquipaObraDbContext _context;
    public AlquilerService(EquipaObraDbContext context) => _context = context;

    public async Task<AlquilerDto> ObtenerAsync(int id)
    {
        var alquiler = await _context.Alquileres.AsNoTracking()
            .Where(a => a.Id == id).Select(AlquilerMapeo.ADto).FirstOrDefaultAsync();
        return alquiler ?? throw new RecursoNoEncontradoException($"No existe el alquiler con id {id}.");
    }

    public Task<AlquilerDto> CrearAsync(AlquilerGuardarDto dto)
    {
        int? idGuardado = null;
        return _context.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            // Si se perdió la confirmación del COMMIT, no insertar otra operación.
            if (idGuardado is int id && await _context.Alquileres.AsNoTracking().AnyAsync(a => a.Id == id))
                return await ObtenerAsync(id);
            _context.ChangeTracker.Clear();
            return await CrearEnTransaccionAsync(dto, id => idGuardado = id);
        });
    }

    private async Task<AlquilerDto> CrearEnTransaccionAsync(AlquilerGuardarDto dto, Action<int> registrarId)
    {
        if (dto.FechaInicio.Date < DateTime.Today.AddDays(1))
            throw new ReglaNegocioException("La fecha de inicio debe ser a partir del día siguiente.");

        await using var transaccion = await _context.Database.BeginTransactionAsync();
        try
        {
            var alquiler = new Alquiler
            {
                Fecha = DateTime.Now,
                ClienteRuc = dto.ClienteRuc.Trim(),
                RazonSocial = dto.RazonSocial.Trim(),
                Correo = dto.Correo.Trim(),
                Telefono = dto.Telefono.Trim(),
                DireccionObra = dto.DireccionObra.Trim(),
                FechaInicio = dto.FechaInicio,
                Estado = "Activo"
            };

            decimal subtotalGeneral = 0m;
            decimal garantiaGeneral = 0m;

            foreach (var linea in dto.AlquilerDetalles.OrderBy(d => d.IdEquipo))
            {
                // El UPDATE condicional evita que dos solicitudes simultáneas alquilen el mismo stock.
                var filas = await _context.Equipos
                    .Where(e => e.Id == linea.IdEquipo && e.Activo && e.UnidadesDisponibles >= linea.Cantidad)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(e => e.UnidadesDisponibles, e => e.UnidadesDisponibles - linea.Cantidad));

                if (filas == 0)
                {
                    var existe = await _context.Equipos.AsNoTracking()
                        .AnyAsync(e => e.Id == linea.IdEquipo && e.Activo);
                    if (!existe)
                        throw new ReglaNegocioException($"El equipo {linea.IdEquipo} no existe o está inactivo.");
                    var disponible = await _context.Equipos.Where(e => e.Id == linea.IdEquipo)
                        .Select(e => e.UnidadesDisponibles).FirstAsync();
                    throw new ReglaNegocioException($"Stock insuficiente para el equipo {linea.IdEquipo}. Disponibles: {disponible}.");
                }

                var equipo = await _context.Equipos.AsNoTracking()
                    .Where(e => e.Id == linea.IdEquipo)
                    .Select(e => new { e.TarifaDiaria, e.Garantia })
                    .FirstAsync();

                var bruto = linea.Cantidad * linea.Dias * equipo.TarifaDiaria;
                var descuento = linea.Dias > 14 ? decimal.Round(bruto * 0.10m, 2, MidpointRounding.AwayFromZero) : 0m;
                var subtotalLinea = decimal.Round(bruto - descuento, 2, MidpointRounding.AwayFromZero);

                alquiler.AlquilerDetalles.Add(new AlquilerDetalle
                {
                    IdEquipo = linea.IdEquipo,
                    Cantidad = linea.Cantidad,
                    Dias = linea.Dias,
                    TarifaDiaria = equipo.TarifaDiaria,
                    Descuento = descuento,
                    Subtotal = subtotalLinea
                });

                subtotalGeneral += subtotalLinea;
                garantiaGeneral += linea.Cantidad * equipo.Garantia;
            }

            alquiler.Subtotal = subtotalGeneral;
            alquiler.GarantiaTotal = garantiaGeneral;
            alquiler.Total = subtotalGeneral + garantiaGeneral;

            _context.Alquileres.Add(alquiler);
            await _context.SaveChangesAsync();
            registrarId(alquiler.Id);
            var respuesta = await ObtenerAsync(alquiler.Id);
            await transaccion.CommitAsync();
            return respuesta;
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }

    public Task DevolverAsync(int id) => CerrarAsync(id, "Devuelto");

    public Task AnularAsync(int id) => CerrarAsync(id, "Anulado");

    private Task CerrarAsync(int id, string estado)
    {
        var commitIntentado = false;
        return _context.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
            // Una respuesta perdida después del COMMIT no debe reponer otra vez.
            if (commitIntentado && await _context.Alquileres.AsNoTracking()
                    .AnyAsync(a => a.Id == id && a.Estado == estado))
                return;
            await CerrarEnTransaccionAsync(id, estado, () => commitIntentado = true);
        });
    }

    private async Task CerrarEnTransaccionAsync(int id, string estado, Action antesDeCommit)
    {
        await using var transaccion = await _context.Database.BeginTransactionAsync();
        try
        {
            var detalles = await _context.AlquilerDetalles.AsNoTracking()
                .Where(d => d.IdAlquiler == id)
                .Select(d => new { d.IdEquipo, d.Cantidad })
                .ToListAsync();

            if (detalles.Count == 0)
            {
                var existe = await _context.Alquileres.AnyAsync(a => a.Id == id);
                if (!existe) throw new RecursoNoEncontradoException($"No existe el alquiler con id {id}.");
                throw new ReglaNegocioException("El alquiler no tiene líneas para devolver.");
            }

            // La transición condicional evita que dos solicitudes repongan el mismo alquiler.
            var actualizado = await _context.Alquileres
                .Where(a => a.Id == id && a.Estado == "Activo")
                .ExecuteUpdateAsync(setters => setters.SetProperty(a => a.Estado, estado));

            if (actualizado == 0)
                throw new ReglaNegocioException("El alquiler ya fue anulado o devuelto.");

            foreach (var detalle in detalles)
            {
                await _context.Equipos
                    .Where(e => e.Id == detalle.IdEquipo)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(e => e.UnidadesDisponibles, e => e.UnidadesDisponibles + detalle.Cantidad));
            }

            antesDeCommit();
            await transaccion.CommitAsync();
        }
        catch
        {
            await transaccion.RollbackAsync();
            throw;
        }
    }
}
