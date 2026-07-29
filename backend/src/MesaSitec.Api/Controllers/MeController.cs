using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Aplicacion.Dtos;
using MesaSitec.Aplicacion.Servicios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MesaSitec.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUsuario _currentUsuario;

    public MeController(IAppDbContext db, ICurrentUsuario currentUsuario)
    {
        _db = db;
        _currentUsuario = currentUsuario;
    }

    [HttpGet]
    public async Task<ActionResult<UsuarioDto>> Perfil(CancellationToken ct)
    {
        var usuario = await _db.Usuarios
            .Include(u => u.Tenant)
            .FirstAsync(u => u.Id == _currentUsuario.UsuarioId, ct);

        return Ok(AuthService.MapearUsuario(usuario));
    }
}
