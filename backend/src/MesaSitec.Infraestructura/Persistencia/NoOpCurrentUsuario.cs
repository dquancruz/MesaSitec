using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Dominio.Enums;

namespace MesaSitec.Infraestructura.Persistencia;

/// <summary>Implementación neutra usada solo en tiempo de diseño (dotnet ef migrations) — nunca en runtime.</summary>
internal sealed class NoOpCurrentUsuario : ICurrentUsuario
{
    public bool EstaAutenticado => false;
    public Guid UsuarioId => Guid.Empty;
    public Guid TenantId => Guid.Empty;
    public Rol Rol => Rol.Admin;
}
