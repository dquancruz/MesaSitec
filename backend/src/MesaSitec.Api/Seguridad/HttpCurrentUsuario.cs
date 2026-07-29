using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Dominio.Enums;

namespace MesaSitec.Api.Seguridad;

/// <summary>
/// Resuelve ICurrentUsuario a partir de los claims del JWT en el HttpContext actual. Las propiedades nunca
/// lanzan cuando no hay usuario autenticado (devuelven valores neutros) porque el filtro global de tenant de
/// EF Core evalúa TenantId como parámetro de consulta incluso en la rama "no autenticado" de la condición.
/// </summary>
public class HttpCurrentUsuario : ICurrentUsuario
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpCurrentUsuario(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private System.Security.Claims.ClaimsPrincipal? Usuario => _httpContextAccessor.HttpContext?.User;

    public bool EstaAutenticado => Usuario?.Identity?.IsAuthenticated ?? false;

    public Guid UsuarioId =>
        EstaAutenticado && Guid.TryParse(Usuario!.FindFirst("sub")?.Value, out var id) ? id : Guid.Empty;

    public Guid TenantId =>
        EstaAutenticado && Guid.TryParse(Usuario!.FindFirst("tenantId")?.Value, out var id) ? id : Guid.Empty;

    public Rol Rol =>
        EstaAutenticado && Enum.TryParse<Rol>(Usuario!.FindFirst("rol")?.Value, out var rol) ? rol : Rol.Solicitante;
}
