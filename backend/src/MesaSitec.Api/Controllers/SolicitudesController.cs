using MesaSitec.Aplicacion.Dtos;
using MesaSitec.Aplicacion.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MesaSitec.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class SolicitudesController : ControllerBase
{
    private readonly SolicitudService _solicitudService;

    public SolicitudesController(SolicitudService solicitudService)
    {
        _solicitudService = solicitudService;
    }

    [HttpGet]
    public async Task<ActionResult<SolicitudesPaginadasDto>> Listar([FromQuery] SolicitudesQueryParams query, CancellationToken ct)
    {
        var filtro = new SolicitudesFiltroDto
        {
            Estado = query.Estado,
            Prioridad = query.Prioridad,
            CategoriaId = query.CategoriaId,
            AgenteId = query.AgenteId,
            Q = query.Q,
            Vencidas = query.Vencidas,
            Page = query.Page ?? 1,
            PageSize = query.PageSize ?? 20,
            Sort = query.Sort
        };

        return Ok(await _solicitudService.ListarAsync(filtro, ct));
    }

    [HttpPost]
    public async Task<ActionResult<SolicitudDetalleDto>> Crear(CrearSolicitudRequestDto dto, CancellationToken ct)
    {
        var creada = await _solicitudService.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(Detalle), new { id = creada.Id }, creada);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SolicitudDetalleDto>> Detalle(Guid id, CancellationToken ct) =>
        Ok(await _solicitudService.ObtenerDetalleAsync(id, ct));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SolicitudDetalleDto>> Editar(Guid id, EditarSolicitudRequestDto dto, CancellationToken ct) =>
        Ok(await _solicitudService.EditarAsync(id, dto, ct));

    [HttpPost("{id:guid}/transiciones")]
    public async Task<ActionResult<SolicitudDetalleDto>> Transicion(Guid id, TransicionRequestDto dto, CancellationToken ct) =>
        Ok(await _solicitudService.EjecutarTransicionAsync(id, dto, ct));
}
