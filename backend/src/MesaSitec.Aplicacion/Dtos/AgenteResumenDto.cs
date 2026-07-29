namespace MesaSitec.Aplicacion.Dtos;

/// <summary>Candidato válido para RN-05 (asignar): activo, de la misma organización, rol Agente o Admin.</summary>
public sealed class AgenteResumenDto
{
    public Guid Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
}
