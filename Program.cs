using EquipaObra.Data;
using EquipaObra.Errores;
using EquipaObra.Servicios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<EquipaObraDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("EquipaObraDB"), sql =>
        sql.EnableRetryOnFailure(6, TimeSpan.FromSeconds(15), null)));

builder.Services.AddScoped<IEquipoService, EquipoService>();
builder.Services.AddScoped<IAlquilerService, AlquilerService>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<IReporteService, ReporteService>();

builder.Services.AddExceptionHandler<ManejadorGlobalDeErrores>();
builder.Services.AddProblemDetails();

builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFront", policy =>
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173", "http://localhost:4173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (args.Contains("--inicializar"))
{
    using var scope = app.Services.CreateScope();
    await Inicializacion.EjecutarAsync(scope.ServiceProvider);
    return;
}

app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseCors("ReactFront");
app.UseAuthorization();
app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Habilitado"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Map("/api/{**path}", () => Results.NotFound());
app.MapFallbackToFile("index.html");
app.Run();
