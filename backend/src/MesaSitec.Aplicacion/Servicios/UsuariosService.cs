using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Aplicacion.Dtos;
using MesaSitec.Dominio.Enums;
using Microsoft.EntityFrameworkCore;

namespace MesaSitec.Aplicacion.Servicios;

public class UsuariosService
{
    private readonly IAppDbContext _db;

    public UsuariosService(IAppDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// No forma parte del contrato original de 9 endpoints: se agregó porque el enunciado no provee
    /// ninguna forma de listar agentes, y sin eso la acción "asignar" es imposible de usar desde la UI.
    /// Devuelve exactamente los candidatos válidos según RN-05 (activo, Agente o Admin).
    /// </summary>
    public async Task<List<AgenteResumenDto>> ListarAgentesAsync(CancellationToken ct)
    {
        return await _db.Usuarios
            .Where(u => u.Activo && (u.Rol == Rol.Agente || u.Rol == Rol.Admin))
            .OrderBy(u => u.Nombre)
            .Select(u => new AgenteResumenDto { Id = u.Id, Nombre = u.Nombre, Email = u.Email })
            .ToListAsync(ct);
    }
}
