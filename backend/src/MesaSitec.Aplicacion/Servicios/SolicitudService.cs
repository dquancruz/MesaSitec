using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Aplicacion.Dtos;
using MesaSitec.Dominio.Entidades;
using MesaSitec.Dominio.Enums;
using MesaSitec.Dominio.Excepciones;
using MesaSitec.Dominio.Reglas;
using Microsoft.EntityFrameworkCore;

namespace MesaSitec.Aplicacion.Servicios;

public class SolicitudService
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUsuario _currentUsuario;

    public SolicitudService(IAppDbContext db, ICurrentUsuario currentUsuario)
    {
        _db = db;
        _currentUsuario = currentUsuario;
    }

    public async Task<SolicitudesPaginadasDto> ListarAsync(SolicitudesFiltroDto filtro, CancellationToken ct)
    {
        if (filtro.Page < 1)
        {
            throw new ParametroInvalidoException("El parámetro 'page' debe ser mayor o igual a 1.");
        }

        if (filtro.PageSize < 1 || filtro.PageSize > 100)
        {
            throw new ParametroInvalidoException("El parámetro 'pageSize' debe estar entre 1 y 100.");
        }

        var ahora = DateTime.UtcNow;
        IQueryable<Solicitud> query = _db.Solicitudes;

        if (!PermisoPolicy.PuedeListarTodas(_currentUsuario.Rol))
        {
            query = query.Where(s => s.SolicitanteId == _currentUsuario.UsuarioId);
        }

        if (filtro.Estado is { } estado)
        {
            query = query.Where(s => s.Estado == estado);
        }

        if (filtro.Prioridad is { } prioridad)
        {
            query = query.Where(s => s.Prioridad == prioridad);
        }

        if (filtro.CategoriaId is { } categoriaId)
        {
            query = query.Where(s => s.CategoriaId == categoriaId);
        }

        if (filtro.AgenteId is { } agenteId)
        {
            query = query.Where(s => s.AgenteId == agenteId);
        }

        if (!string.IsNullOrWhiteSpace(filtro.Q))
        {
            var q = filtro.Q.ToLower();
            query = query.Where(s =>
                s.Titulo.ToLower().Contains(q) ||
                s.Descripcion.ToLower().Contains(q) ||
                s.Codigo.ToLower().Contains(q));
        }

        if (filtro.Vencidas is { } vencidas)
        {
            query = vencidas
                ? query.Where(s => s.FechaLimiteSla < ahora && !EstadosFinales.Contains(s.Estado))
                : query.Where(s => !(s.FechaLimiteSla < ahora && !EstadosFinales.Contains(s.Estado)));
        }

        query = AplicarOrden(query, filtro.Sort);

        var total = await query.CountAsync(ct);
        var totalPaginas = total == 0 ? 0 : (int)Math.Ceiling(total / (double)filtro.PageSize);

        var items = await query
            .Skip((filtro.Page - 1) * filtro.PageSize)
            .Take(filtro.PageSize)
            .Include(s => s.Categoria)
            .Include(s => s.Agente)
            .ToListAsync(ct);

        return new SolicitudesPaginadasDto
        {
            Items = items.Select(s => MapearListItem(s, ahora)).ToList(),
            Page = filtro.Page,
            PageSize = filtro.PageSize,
            Total = total,
            TotalPaginas = totalPaginas
        };
    }

    public async Task<SolicitudDetalleDto> ObtenerDetalleAsync(Guid id, CancellationToken ct)
    {
        var solicitud = await CargarConIncludesAsync(id, ct);
        VerificarPuedeVer(solicitud);
        return MapearDetalle(solicitud, DateTime.UtcNow);
    }

    public async Task<SolicitudDetalleDto> CrearAsync(CrearSolicitudRequestDto dto, CancellationToken ct)
    {
        ValidarTituloYDescripcion(dto.Titulo, dto.Descripcion);

        var categoria = await _db.Categorias.FirstOrDefaultAsync(c => c.Id == dto.CategoriaId && c.Activo, ct)
            ?? throw new ValidacionException(new Dictionary<string, string[]>
            {
                ["categoriaId"] = new[] { "La categoría indicada no existe o no está activa." }
            });

        var ahora = DateTime.UtcNow;
        var correlativo = await SiguienteCorrelativoAsync(ahora.Year, ct);

        var solicitud = new Solicitud
        {
            Id = Guid.NewGuid(),
            TenantId = _currentUsuario.TenantId,
            Codigo = $"SOL-{ahora.Year}-{correlativo:D5}",
            Titulo = dto.Titulo,
            Descripcion = dto.Descripcion,
            CategoriaId = categoria.Id,
            Prioridad = dto.Prioridad,
            Estado = Estado.Nueva,
            SolicitanteId = _currentUsuario.UsuarioId,
            FechaCreacion = ahora,
            FechaLimiteSla = SlaCalculator.CalcularFechaLimite(ahora, categoria.SlaHoras, dto.Prioridad)
        };

        _db.Solicitudes.Add(solicitud);
        await _db.SaveChangesAsync(ct);

        return await ObtenerDetalleAsync(solicitud.Id, ct);
    }

    public async Task<SolicitudDetalleDto> EditarAsync(Guid id, EditarSolicitudRequestDto dto, CancellationToken ct)
    {
        var solicitud = await CargarConIncludesAsync(id, ct);
        var esPropia = solicitud.SolicitanteId == _currentUsuario.UsuarioId;

        if (!PermisoPolicy.PuedeEditar(_currentUsuario.Rol, esPropia, solicitud.Estado))
        {
            throw new OperacionNoPermitidaException("Tu rol no permite editar esta solicitud en su estado actual.");
        }

        ValidarTituloYDescripcion(dto.Titulo, dto.Descripcion);

        var categoria = await _db.Categorias.FirstOrDefaultAsync(c => c.Id == dto.CategoriaId && c.Activo, ct)
            ?? throw new ValidacionException(new Dictionary<string, string[]>
            {
                ["categoriaId"] = new[] { "La categoría indicada no existe o no está activa." }
            });

        var cambiaCategoriaOPrioridad = solicitud.CategoriaId != dto.CategoriaId || solicitud.Prioridad != dto.Prioridad;

        solicitud.Titulo = dto.Titulo;
        solicitud.Descripcion = dto.Descripcion;
        solicitud.CategoriaId = categoria.Id;
        solicitud.Prioridad = dto.Prioridad;

        // RN-04: solo se recalcula si la solicitud aún no está en un estado final; fechaCreacion nunca se toca.
        if (cambiaCategoriaOPrioridad && EstadoNoFinal(solicitud.Estado))
        {
            solicitud.FechaLimiteSla = SlaCalculator.CalcularFechaLimite(solicitud.FechaCreacion, categoria.SlaHoras, dto.Prioridad);
        }

        await _db.SaveChangesAsync(ct);

        return await ObtenerDetalleAsync(solicitud.Id, ct);
    }

    public async Task<SolicitudDetalleDto> EjecutarTransicionAsync(Guid id, TransicionRequestDto dto, CancellationToken ct)
    {
        var solicitud = await CargarConIncludesAsync(id, ct);
        var esPropia = solicitud.SolicitanteId == _currentUsuario.UsuarioId;

        if (!Enum.TryParse<Accion>(dto.Accion, ignoreCase: true, out var accion))
        {
            throw new TransicionInvalidaException(solicitud.Estado, dto.Accion);
        }

        if (!PermisoPolicy.PuedeEjecutarAccion(_currentUsuario.Rol, accion, esPropia))
        {
            throw new OperacionNoPermitidaException("Tu rol no permite ejecutar esta acción.");
        }

        if (!SolicitudEstadoMachine.EsValida(solicitud.Estado, accion))
        {
            throw new TransicionInvalidaException(solicitud.Estado, accion);
        }

        if (accion == Accion.Asignar)
        {
            var agente = dto.AgenteId is { } agenteId
                ? await _db.Usuarios.FirstOrDefaultAsync(u => u.Id == agenteId, ct)
                : null;

            if (agente is null || !agente.Activo || agente.TenantId != _currentUsuario.TenantId ||
                agente.Rol is not (Rol.Agente or Rol.Admin))
            {
                throw new AgenteInvalidoException();
            }

            solicitud.AgenteId = agente.Id;
        }

        if (accion is Accion.Resolver or Accion.Cancelar && !MotivoPolicy.EsValido(accion, dto.Motivo))
        {
            var minimo = accion == Accion.Resolver ? MotivoPolicy.MinimoResolver : MotivoPolicy.MinimoCancelar;
            throw new MotivoRequeridoException($"El motivo debe tener al menos {minimo} caracteres.");
        }

        solicitud.Estado = SolicitudEstadoMachine.Aplicar(solicitud.Estado, accion);

        if (accion == Accion.Resolver)
        {
            solicitud.MotivoResolucion = dto.Motivo!.Trim();
            solicitud.FechaResolucion = DateTime.UtcNow;
        }

        if (accion == Accion.Cancelar)
        {
            solicitud.MotivoCancelacion = dto.Motivo!.Trim();
        }

        await _db.SaveChangesAsync(ct);

        return await ObtenerDetalleAsync(solicitud.Id, ct);
    }

    private async Task<int> SiguienteCorrelativoAsync(int year, CancellationToken ct) =>
        await _db.Solicitudes.CountAsync(s => s.FechaCreacion.Year == year, ct) + 1;

    /// <summary>
    /// RN-01 ya garantiza que un id de otro tenant no aparezca aquí (el filtro global lo excluye, produciendo
    /// el mismo 404 que "no existe"). Esta capa solo añade RN-03: un Solicitante no puede ver tickets ajenos.
    /// </summary>
    private async Task<Solicitud> CargarConIncludesAsync(Guid id, CancellationToken ct)
    {
        var solicitud = await _db.Solicitudes
            .Include(s => s.Categoria)
            .Include(s => s.Agente)
            .Include(s => s.Solicitante)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        return solicitud ?? throw new RecursoNoEncontradoException();
    }

    private void VerificarPuedeVer(Solicitud solicitud)
    {
        var esPropia = solicitud.SolicitanteId == _currentUsuario.UsuarioId;
        if (!PermisoPolicy.PuedeVerDetalle(_currentUsuario.Rol, esPropia))
        {
            throw new OperacionNoPermitidaException("Tu rol no permite ver el detalle de esta solicitud.");
        }
    }

    private static void ValidarTituloYDescripcion(string titulo, string descripcion)
    {
        var errores = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(titulo) || titulo.Length is < 5 or > 120)
        {
            errores["titulo"] = new[] { "El título debe tener entre 5 y 120 caracteres." };
        }

        if (string.IsNullOrWhiteSpace(descripcion) || descripcion.Length is < 10 or > 4000)
        {
            errores["descripcion"] = new[] { "La descripción debe tener entre 10 y 4000 caracteres." };
        }

        if (errores.Count > 0)
        {
            throw new ValidacionException(errores);
        }
    }

    // Array (no un método) a propósito: EF Core traduce `array.Contains(s.Estado)` a un `IN (...)` de SQL;
    // un método regular en el predicado del Where no es traducible y revienta la consulta (ver bug filtro "vencidas").
    private static readonly Estado[] EstadosFinales = { Estado.Resuelta, Estado.Cerrada, Estado.Cancelada };

    private static bool EstadoNoFinal(Estado estado) => !EstadosFinales.Contains(estado);

    private static IQueryable<Solicitud> AplicarOrden(IQueryable<Solicitud> query, string? sort) => sort switch
    {
        "fechaCreacion" => query.OrderBy(s => s.FechaCreacion),
        "-fechaCreacion" => query.OrderByDescending(s => s.FechaCreacion),
        "prioridad" => query.OrderBy(s => s.Prioridad),
        "-prioridad" => query.OrderByDescending(s => s.Prioridad),
        "codigo" => query.OrderBy(s => s.Codigo),
        _ => query.OrderByDescending(s => s.FechaCreacion)
    };

    private static SolicitudListItemDto MapearListItem(Solicitud s, DateTime ahoraUtc) => new()
    {
        Id = s.Id,
        Codigo = s.Codigo,
        Titulo = s.Titulo,
        Estado = s.Estado,
        Prioridad = s.Prioridad,
        Categoria = new CategoriaResumenDto { Id = s.Categoria!.Id, Nombre = s.Categoria.Nombre },
        Agente = s.Agente is null ? null : new UsuarioResumenDto { Id = s.Agente.Id, Nombre = s.Agente.Nombre },
        FechaCreacion = s.FechaCreacion,
        FechaLimiteSla = s.FechaLimiteSla,
        Vencida = SlaCalculator.EstaVencida(s.FechaLimiteSla, s.Estado, ahoraUtc)
    };

    private static SolicitudDetalleDto MapearDetalle(Solicitud s, DateTime ahoraUtc) => new()
    {
        Id = s.Id,
        Codigo = s.Codigo,
        Titulo = s.Titulo,
        Descripcion = s.Descripcion,
        Estado = s.Estado,
        Prioridad = s.Prioridad,
        Categoria = new CategoriaResumenDto { Id = s.Categoria!.Id, Nombre = s.Categoria.Nombre },
        Solicitante = new UsuarioResumenDto { Id = s.Solicitante!.Id, Nombre = s.Solicitante.Nombre },
        Agente = s.Agente is null ? null : new UsuarioResumenDto { Id = s.Agente.Id, Nombre = s.Agente.Nombre },
        FechaCreacion = s.FechaCreacion,
        FechaLimiteSla = s.FechaLimiteSla,
        FechaResolucion = s.FechaResolucion,
        MotivoResolucion = s.MotivoResolucion,
        MotivoCancelacion = s.MotivoCancelacion,
        Vencida = SlaCalculator.EstaVencida(s.FechaLimiteSla, s.Estado, ahoraUtc)
    };
}
