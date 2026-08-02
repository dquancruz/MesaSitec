using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Aplicacion.Dtos;
using MesaSitec.Aplicacion.Servicios;
using MesaSitec.Dominio.Entidades;
using MesaSitec.Dominio.Enums;
using MesaSitec.Infraestructura.Persistencia;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace MesaSitec.Tests;

/// <summary>
/// Regresión: el filtro "Solo vencidas" llamaba a un método C# (EstadoNoFinal) dentro del Where de EF Core,
/// que no es traducible a SQL y hacía fallar la consulta con InvalidOperationException. Estos tests ejercitan
/// la query contra Sqlite real (no in-memory provider) porque solo el provider relacional intenta traducir
/// la expresión y reproduce el fallo.
/// </summary>
public class SolicitudServiceVencidasTests
{
    private sealed class FakeCurrentUsuario : ICurrentUsuario
    {
        public bool EstaAutenticado => true;
        public Guid UsuarioId { get; } = Guid.NewGuid();
        public Guid TenantId { get; } = Guid.NewGuid();
        public Rol Rol => Rol.Admin;
    }

    private static async Task<(MesaSitecDbContext db, FakeCurrentUsuario usuario, Categoria categoria)> CrearContextoAsync()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<MesaSitecDbContext>().UseSqlite(connection).Options;

        var currentUsuario = new FakeCurrentUsuario();
        var db = new MesaSitecDbContext(options, currentUsuario);
        await db.Database.EnsureCreatedAsync();

        db.Tenants.Add(new Tenant { Id = currentUsuario.TenantId, Nombre = "Tenant" });
        db.Usuarios.Add(new Usuario { Id = currentUsuario.UsuarioId, TenantId = currentUsuario.TenantId, Email = "a@a.com", Nombre = "A", Rol = Rol.Admin });
        var categoria = new Categoria { Id = Guid.NewGuid(), TenantId = currentUsuario.TenantId, Nombre = "Cat", SlaHoras = 24, Activo = true };
        db.Categorias.Add(categoria);
        await db.SaveChangesAsync();

        return (db, currentUsuario, categoria);
    }

    private static Solicitud CrearSolicitud(FakeCurrentUsuario usuario, Categoria categoria, string codigo, DateTime fechaLimiteSla, Estado estado = Estado.Nueva) => new()
    {
        Id = Guid.NewGuid(),
        TenantId = usuario.TenantId,
        Codigo = codigo,
        Titulo = "t",
        Descripcion = "d",
        CategoriaId = categoria.Id,
        Prioridad = Prioridad.Media,
        Estado = estado,
        SolicitanteId = usuario.UsuarioId,
        FechaCreacion = DateTime.UtcNow.AddDays(-2),
        FechaLimiteSla = fechaLimiteSla
    };

    [Fact]
    public async Task Filtro_vencidas_true_devuelve_solo_las_vencidas_no_finales()
    {
        var (db, usuario, categoria) = await CrearContextoAsync();
        await using var _ = db;

        db.Solicitudes.AddRange(
            CrearSolicitud(usuario, categoria, "SOL-1", DateTime.UtcNow.AddDays(-1)), // vencida
            CrearSolicitud(usuario, categoria, "SOL-2", DateTime.UtcNow.AddDays(1)), // no vencida
            CrearSolicitud(usuario, categoria, "SOL-3", DateTime.UtcNow.AddDays(-1), Estado.Resuelta) // vencida pero en estado final
        );
        await db.SaveChangesAsync();

        var service = new SolicitudService(db, usuario);
        var resultado = await service.ListarAsync(new SolicitudesFiltroDto { Vencidas = true }, default);

        Assert.Single(resultado.Items);
        Assert.Equal("SOL-1", resultado.Items[0].Codigo);
    }

    [Fact]
    public async Task Filtro_vencidas_false_excluye_las_vencidas()
    {
        var (db, usuario, categoria) = await CrearContextoAsync();
        await using var _ = db;

        db.Solicitudes.AddRange(
            CrearSolicitud(usuario, categoria, "SOL-1", DateTime.UtcNow.AddDays(-1)), // vencida
            CrearSolicitud(usuario, categoria, "SOL-2", DateTime.UtcNow.AddDays(1)) // no vencida
        );
        await db.SaveChangesAsync();

        var service = new SolicitudService(db, usuario);
        var resultado = await service.ListarAsync(new SolicitudesFiltroDto { Vencidas = false }, default);

        Assert.Single(resultado.Items);
        Assert.Equal("SOL-2", resultado.Items[0].Codigo);
    }
}
