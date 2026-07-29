using Microsoft.AspNetCore.Diagnostics;

namespace MesaSitec.Api.Middleware;

/// <summary>
/// Red de seguridad final: cualquier excepción no controlada (no DominioException) llega aquí en vez de
/// escapar como un 500 con stack trace. Se registra en logs, pero nunca se expone al cliente.
/// </summary>
public class ExcepcionGenericaHandler : IExceptionHandler
{
    private readonly ILogger<ExcepcionGenericaHandler> _logger;

    public ExcepcionGenericaHandler(ILogger<ExcepcionGenericaHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Excepción no controlada procesando {Metodo} {Ruta}", httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        httpContext.Response.ContentType = "application/problem+json";

        var problema = new ErrorRespuestaDto
        {
            Type = "https://mesasitec.local/errores/error-interno",
            Title = "Error interno",
            Status = StatusCodes.Status500InternalServerError,
            Detail = "Ocurrió un error inesperado. Intenta nuevamente más tarde.",
            Codigo = "ERROR_INTERNO"
        };

        await httpContext.Response.WriteAsJsonAsync(problema, cancellationToken);
        return true;
    }
}
