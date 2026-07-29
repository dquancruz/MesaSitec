namespace MesaSitec.Api.Middleware;

/// <summary>Sección 6.1: forma obligatoria de toda respuesta de error (4xx/5xx), como application/problem+json.</summary>
public sealed class ErrorRespuestaDto
{
    public required string Type { get; init; }
    public required string Title { get; init; }
    public required int Status { get; init; }
    public required string Detail { get; init; }
    public required string Codigo { get; init; }
    public IDictionary<string, string[]>? Errores { get; init; }
}
