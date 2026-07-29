using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Dominio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace MesaSitec.Infraestructura.Persistencia;

/// <summary>
/// RN-01: el filtro de tenant se aplica a nivel de modelo (HasQueryFilter), no en cada consulta individual.
/// Así ninguna query nueva puede "olvidarse" de filtrar. Cuando no hay usuario autenticado (login, antes de
/// tener token) el filtro se desactiva para permitir la búsqueda global por email; ningún endpoint anónimo
/// distinto de /auth/login toca Usuario, Categoria o Solicitud.
/// </summary>
public class MesaSitecDbContext : DbContext, IAppDbContext
{
    private readonly ICurrentUsuario _currentUsuario;

    public MesaSitecDbContext(DbContextOptions<MesaSitecDbContext> options, ICurrentUsuario currentUsuario)
        : base(options)
    {
        _currentUsuario = currentUsuario;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Solicitud> Solicitudes => Set<Solicitud>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tenant>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Nombre).IsRequired();
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.Email).IsRequired();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Rol).HasConversion<string>().HasMaxLength(20);
            e.HasOne(u => u.Tenant).WithMany().HasForeignKey(u => u.TenantId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(u => !_currentUsuario.EstaAutenticado || u.TenantId == _currentUsuario.TenantId);
        });

        modelBuilder.Entity<Categoria>(e =>
        {
            e.HasKey(c => c.Id);
            e.HasQueryFilter(c => !_currentUsuario.EstaAutenticado || c.TenantId == _currentUsuario.TenantId);
        });

        modelBuilder.Entity<Solicitud>(e =>
        {
            e.HasKey(s => s.Id);
            // Prioridad se guarda como el int nativo del enum (Baja=0..Critica=3) a propósito: así "ORDER BY"
            // ordena por severidad real sin trabajo extra. Si se guardara como string, el orden sería
            // alfabético (Alta, Baja, Critica, Media) — justo lo que RN-04/6.2 prohíbe explícitamente.
            e.Property(s => s.Estado).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(s => new { s.TenantId, s.Codigo }).IsUnique();
            e.HasOne(s => s.Categoria).WithMany().HasForeignKey(s => s.CategoriaId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Solicitante).WithMany().HasForeignKey(s => s.SolicitanteId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(s => s.Agente).WithMany().HasForeignKey(s => s.AgenteId).OnDelete(DeleteBehavior.Restrict);
            e.HasQueryFilter(s => !_currentUsuario.EstaAutenticado || s.TenantId == _currentUsuario.TenantId);
        });
    }
}
