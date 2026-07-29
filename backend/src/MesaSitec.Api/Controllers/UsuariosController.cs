using MesaSitec.Aplicacion.Dtos;
using MesaSitec.Aplicacion.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MesaSitec.Api.Controllers;

/// <summary>Endpoint adicional fuera del contrato original — ver DECISIONES.md.</summary>
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly UsuariosService _usuariosService;

    public UsuariosController(UsuariosService usuariosService)
    {
        _usuariosService = usuariosService;
    }

    [HttpGet("agentes")]
    public async Task<ActionResult<List<AgenteResumenDto>>> ListarAgentes(CancellationToken ct) =>
        Ok(await _usuariosService.ListarAgentesAsync(ct));
}
