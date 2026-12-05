using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace EquipaObra.Errores;

public class ManejadorGlobalDeErrores : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (estado, titulo, detalle) = exception switch
        {
            RecursoNoEncontradoException => (StatusCodes.Status404NotFound, "Recurso no encontrado", exception.Message),
            ReglaNegocioException => (StatusCodes.Status400BadRequest, "Regla de negocio incumplida", exception.Message),
            DbUpdateException => (StatusCodes.Status409Conflict, "Conflicto con los datos existentes", "El registro está relacionado con otros datos."),
            _ => (StatusCodes.Status500InternalServerError, "Error interno del servidor", "Ocurrió un error inesperado. Inténtelo nuevamente más tarde.")
        };

        var problema = new ProblemDetails
        {
            Status = estado,
            Title = titulo,
            Detail = detalle,
            Instance = httpContext.Request.Path
        };

        httpContext.Response.StatusCode = estado;
        await httpContext.Response.WriteAsJsonAsync(problema, cancellationToken: cancellationToken);
        return true;
    }
}