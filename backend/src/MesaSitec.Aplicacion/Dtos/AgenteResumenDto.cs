namespace MesaSitec.Aplicacion.Dtos;

/// <summary>Candidato válido para RN-05 (asignar): activo, de la misma organización, rol Agente o Admin.</summary>
public sealed class AgenteResumenDto
{
    public required Guid Id { get; init; }
    public required string Nombre { get; init; }
    public required string Email { get; init; }
}
