using MesaSitec.Dominio.Excepciones;
using Microsoft.AspNetCore.Diagnostics;

namespace MesaSitec.Api.Middleware;

/// <summary>Traduce cualquier DominioException a application/problem+json con el `codigo` correspondiente.</summary>
public class DominioExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DominioException dominioException)
        {
            return false;
        }

        var (slug, titulo) = ErrorMetadata.Para(dominioException.Codigo);

        httpContext.Response.StatusCode = dominioException.HttpStatus;
        httpContext.Response.ContentType = "application/problem+json";

        var problema = new ErrorRespuestaDto
        {
            Type = $"https://mesasitec.local/errores/{slug}",
            Title = titulo,
            Status = dominioException.HttpStatus,
            Detail = dominioException.Message,
            Codigo = dominioException.Codigo,
            Errores = dominioException.Errores
        };

        await httpContext.Response.WriteAsJsonAsync(problema, cancellationToken);
        return true;
    }
}
