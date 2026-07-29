using MesaSitec.Dominio.Enums;

namespace MesaSitec.Aplicacion.Abstracciones;

/// <summary>
/// Contexto del usuario autenticado, resuelto por la Api a partir de los claims del JWT
/// (sub, tenantId, rol). El filtro global de tenant de RN-01 depende de esta abstracción,
/// de modo que Infraestructura nunca conoce nada sobre ASP.NET o HttpContext.
/// </summary>
public interface ICurrentUsuario
{
    bool EstaAutenticado { get; }
    Guid UsuarioId { get; }
    Guid TenantId { get; }
    Rol Rol { get; }
}
