using EquipaObra.Models;
using EquipaObra.Dtos;
using EquipaObra.Servicios;
using Microsoft.EntityFrameworkCore;

namespace EquipaObra.Data;

public static class Inicializacion
{
    public static async Task EjecutarAsync(IServiceProvider servicios)
    {
        var db = servicios.GetRequiredService<EquipaObraDbContext>();
        Directory.CreateDirectory("database");
        await File.WriteAllTextAsync("database/esquema-generado.sql", db.Database.GenerateCreateScript());
        await db.Database.EnsureCreatedAsync();
        if (await db.Equipos.AnyAsync())
        {
            Console.WriteLine("La base ya contiene equipos. Se conserva su información.");
            return;
        }
        await db.Database.CreateExecutionStrategy().ExecuteAsync(async () =>
        {
        db.ChangeTracker.Clear();
        // Una confirmación de COMMIT perdida no debe duplicar el catálogo.
        if (await db.Equipos.AnyAsync()) return;
        await using var transaction = await db.Database.BeginTransactionAsync();
        if (!await db.CategoriaEquipos.AnyAsync())
            db.CategoriaEquipos.AddRange(new[] { "Andamios", "Mezcladoras", "Compactadoras", "Generadores", "Herramientas" }
                .Select(nombre => new CategoriaEquipo { Nombre = nombre }));
        if (!await db.Marcas.AnyAsync())
            db.Marcas.AddRange(new[] { "Bosch", "Makita", "Honda", "Wacker", "Sima" }
                .Select(nombre => new Marca { Nombre = nombre, PaisOrigen = "Internacional" }));
        await db.SaveChangesAsync();
        var categorias = await db.CategoriaEquipos.OrderBy(c => c.Id).ToListAsync();
        var marcas = await db.Marcas.OrderBy(m => m.Id).ToListAsync();
        string[] nombres = {
            "Andamio tubular", "Andamio multidireccional", "Andamio plegable", "Torre móvil",
            "Mezcladora 9 pies", "Mezcladora 11 pies", "Mezcladora eléctrica", "Mezcladora portátil",
            "Plancha compactadora", "Apisonador", "Rodillo vibratorio", "Compactadora reversible",
            "Generador 3 kW", "Generador 5 kW", "Generador 8 kW", "Generador diésel",
            "Rotomartillo", "Demoledor", "Cortadora de concreto", "Vibrador de concreto",
            "Esmeril angular", "Taladro percutor"
        };
        for (var i = 0; i < nombres.Length; i++)
            db.Equipos.Add(new Equipo {
                Codigo = $"EQ-{i + 1:000}", Nombre = nombres[i],
                Descripcion = "Equipo para obras de construcción. Consulte las condiciones de uso y seguridad.",
                IdCategoria = categorias[Math.Min(i / 4, 4)].Id, IdMarca = marcas[i % marcas.Count].Id,
                TarifaDiaria = 35 + i * 10, Garantia = 100 + i * 20,
                UnidadesDisponibles = i >= 20 ? 0 : 10, RequiereOperador = i == 10 || i == 15,
                Destacado = i < 4, Activo = true
            });
        await db.SaveChangesAsync();
        await transaction.CommitAsync();
        });
        var alquileres = servicios.GetRequiredService<IAlquilerService>();
        foreach (var equipo in await db.Equipos.AsNoTracking().OrderBy(e => e.Id).Take(3).ToListAsync())
            await alquileres.CrearAsync(new AlquilerGuardarDto {
                ClienteRuc = "20123456789", RazonSocial = "Constructora de demostración",
                Correo = "demo@example.com", Telefono = "987654321",
                DireccionObra = "Av. Ejemplo 123, Lima", FechaInicio = DateTime.Today.AddDays(2),
                AlquilerDetalles = new() { new() { IdEquipo = equipo.Id, Cantidad = 1, Dias = 15 } }
            });
        Console.WriteLine("Carga completada. Datos ficticios para la sustentación.");
    }
}
