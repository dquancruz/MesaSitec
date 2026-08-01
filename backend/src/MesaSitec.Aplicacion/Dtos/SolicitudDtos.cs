using MesaSitec.Dominio.Enums;

namespace MesaSitec.Aplicacion.Dtos;

public sealed class CategoriaResumenDto
{
    public required Guid Id { get; init; }
    public required string Nombre { get; init; }
}

public sealed class UsuarioResumenDto
{
    public required Guid Id { get; init; }
    public required string Nombre { get; init; }
}

public sealed class SolicitudListItemDto
{
    public required Guid Id { get; init; }
    public required string Codigo { get; init; }
    public required string Titulo { get; init; }
    public required Estado Estado { get; init; }
    public required Prioridad Prioridad { get; init; }
    public required CategoriaResumenDto Categoria { get; init; }
    public UsuarioResumenDto? Agente { get; init; }
    public required DateTime FechaCreacion { get; init; }
    public required DateTime FechaLimiteSla { get; init; }
    public required bool Vencida { get; init; }
}

public sealed class SolicitudDetalleDto
{
    public required Guid Id { get; init; }
    public required string Codigo { get; init; }
    public required string Titulo { get; init; }
    public required string Descripcion { get; init; }
    public required Estado Estado { get; init; }
    public required Prioridad Prioridad { get; init; }
    public required CategoriaResumenDto Categoria { get; init; }
    public required UsuarioResumenDto Solicitante { get; init; }
    public UsuarioResumenDto? Agente { get; init; }
    public required DateTime FechaCreacion { get; init; }
    public required DateTime FechaLimiteSla { get; init; }
    public DateTime? FechaResolucion { get; init; }
    public string? MotivoResolucion { get; init; }
    public string? MotivoCancelacion { get; init; }
    public required bool Vencida { get; init; }
}

public sealed class SolicitudesPaginadasDto
{
    public required IReadOnlyList<SolicitudListItemDto> Items { get; init; }
    public required int Page { get; init; }
    public required int PageSize { get; init; }
    public required int Total { get; init; }
    public required int TotalPaginas { get; init; }
}

public sealed class SolicitudesFiltroDto
{
    public Estado? Estado { get; init; }
    public Prioridad? Prioridad { get; init; }
    public Guid? CategoriaId { get; init; }
    public Guid? AgenteId { get; init; }
    public string? Q { get; init; }
    public bool? Vencidas { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
    public string? Sort { get; init; }
}

public sealed record CrearSolicitudRequestDto(string Titulo, string Descripcion, Guid CategoriaId, Prioridad Prioridad);

public sealed record EditarSolicitudRequestDto(string Titulo, string Descripcion, Guid CategoriaId, Prioridad Prioridad);

public sealed record TransicionRequestDto(string Accion, Guid? AgenteId, string? Motivo);
