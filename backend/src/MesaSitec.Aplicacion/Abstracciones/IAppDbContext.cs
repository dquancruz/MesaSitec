using MesaSitec.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace MesaSitec.Aplicacion.Abstracciones;

/// <summary>
/// Puerto mínimo hacia la persistencia: expone los DbSet necesarios sin exponer detalles de EF Core/SQLite
/// a Aplicacion. Se prefirió esto a un repositorio por entidad para no añadir una capa de indirección que,
/// para el alcance de esta prueba, no aporta valor real (se documenta en DECISIONES.md).
/// </summary>
public interface IAppDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<Usuario> Usuarios { get; }
    DbSet<Categoria> Categorias { get; }
    DbSet<Solicitud> Solicitudes { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
