using MesaSitec.Dominio.Enums;

namespace MesaSitec.Aplicacion.Dtos;

public sealed class CategoriaResumenDto
{
    public Guid Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
}

public sealed class UsuarioResumenDto
{
    public Guid Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
}

public sealed class SolicitudListItemDto
{
    public Guid Id { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Titulo { get; init; } = string.Empty;
    public Estado Estado { get; init; }
    public Prioridad Prioridad { get; init; }
    public CategoriaResumenDto Categoria { get; init; } = null!;
    public UsuarioResumenDto? Agente { get; init; }
    public DateTime FechaCreacion { get; init; }
    public DateTime FechaLimiteSla { get; init; }
    public bool Vencida { get; init; }
}

public sealed class SolicitudDetalleDto
{
    public Guid Id { get; init; }
    public string Codigo { get; init; } = string.Empty;
    public string Titulo { get; init; } = string.Empty;
    public string Descripcion { get; init; } = string.Empty;
    public Estado Estado { get; init; }
    public Prioridad Prioridad { get; init; }
    public CategoriaResumenDto Categoria { get; init; } = null!;
    public UsuarioResumenDto Solicitante { get; init; } = null!;
    public UsuarioResumenDto? Agente { get; init; }
    public DateTime FechaCreacion { get; init; }
    public DateTime FechaLimiteSla { get; init; }
    public DateTime? FechaResolucion { get; init; }
    public string? MotivoResolucion { get; init; }
    public string? MotivoCancelacion { get; init; }
    public bool Vencida { get; init; }
}

public sealed class SolicitudesPaginadasDto
{
    public IReadOnlyList<SolicitudListItemDto> Items { get; init; } = Array.Empty<SolicitudListItemDto>();
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int Total { get; init; }
    public int TotalPaginas { get; init; }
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
