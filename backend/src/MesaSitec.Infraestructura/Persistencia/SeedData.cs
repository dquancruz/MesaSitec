using MesaSitec.Dominio.Entidades;
using MesaSitec.Dominio.Enums;
using MesaSitec.Dominio.Reglas;
using Microsoft.EntityFrameworkCore;

namespace MesaSitec.Infraestructura.Persistencia;

/// <summary>
/// Sección 6.3: siembra idempotente (solo si la base está vacía). Todas las fechas se generan como
/// desplazamientos fijos respecto a SEED_FECHA_BASE — nunca respecto a DateTime.UtcNow — para que los
/// datos sean idénticos sin importar cuándo se ejecute la aplicación.
/// </summary>
public static class SeedData
{
    public const string PasswordSemilla = "Sitec.2026";

    private static readonly Estado[] CicloEstados =
    {
        Estado.Nueva, Estado.Asignada, Estado.EnProceso, Estado.Resuelta, Estado.Cerrada, Estado.Cancelada
    };

    private static readonly Prioridad[] CicloPrioridades =
    {
        Prioridad.Baja, Prioridad.Media, Prioridad.Alta, Prioridad.Critica
    };

    public static async Task EnsureSeedAsync(MesaSitecDbContext db, DateTime seedFechaBase)
    {
        if (await db.Tenants.AnyAsync())
        {
            return;
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(PasswordSemilla);

        var norte = new Tenant { Id = Guid.NewGuid(), Nombre = "Cooperativa Norte", Activo = true };
        var sur = new Tenant { Id = Guid.NewGuid(), Nombre = "Bufete Sur", Activo = true };
        db.Tenants.AddRange(norte, sur);

        var adminNorte = NuevoUsuario(norte.Id, "admin@norte.test", "Admin Norte", Rol.Admin, passwordHash);
        var agente1Norte = NuevoUsuario(norte.Id, "agente1@norte.test", "Agente Uno Norte", Rol.Agente, passwordHash);
        var agente2Norte = NuevoUsuario(norte.Id, "agente2@norte.test", "Agente Dos Norte", Rol.Agente, passwordHash);
        var user1Norte = NuevoUsuario(norte.Id, "user1@norte.test", "Usuario Uno Norte", Rol.Solicitante, passwordHash);
        var user2Norte = NuevoUsuario(norte.Id, "user2@norte.test", "Usuario Dos Norte", Rol.Solicitante, passwordHash);
        var adminSur = NuevoUsuario(sur.Id, "admin@sur.test", "Admin Sur", Rol.Admin, passwordHash);
        var user1Sur = NuevoUsuario(sur.Id, "user1@sur.test", "Usuario Uno Sur", Rol.Solicitante, passwordHash);

        db.Usuarios.AddRange(adminNorte, agente1Norte, agente2Norte, user1Norte, user2Norte, adminSur, user1Sur);

        var nombresCategorias = new (string Nombre, int SlaHoras)[]
        {
            ("Incidente", 8),
            ("Requerimiento", 40),
            ("Consulta", 24),
            ("Falla crítica", 4)
        };

        var categoriasNorte = nombresCategorias
            .Select(c => new Categoria { Id = Guid.NewGuid(), TenantId = norte.Id, Nombre = c.Nombre, SlaHoras = c.SlaHoras, Activo = true })
            .ToArray();
        var categoriasSur = nombresCategorias
            .Select(c => new Categoria { Id = Guid.NewGuid(), TenantId = sur.Id, Nombre = c.Nombre, SlaHoras = c.SlaHoras, Activo = true })
            .ToArray();

        db.Categorias.AddRange(categoriasNorte);
        db.Categorias.AddRange(categoriasSur);

        var solicitudesNorte = GenerarSolicitudes(
            norte.Id, cantidad: 25, seedFechaBase, categoriasNorte,
            solicitantes: new[] { user1Norte, user2Norte },
            agentes: new[] { agente1Norte, agente2Norte });

        var solicitudesSur = GenerarSolicitudes(
            sur.Id, cantidad: 8, seedFechaBase, categoriasSur,
            solicitantes: new[] { user1Sur },
            agentes: new[] { adminSur });

        db.Solicitudes.AddRange(solicitudesNorte);
        db.Solicitudes.AddRange(solicitudesSur);

        await db.SaveChangesAsync();
    }

    private static Usuario NuevoUsuario(Guid tenantId, string email, string nombre, Rol rol, string passwordHash) => new()
    {
        Id = Guid.NewGuid(),
        TenantId = tenantId,
        Email = email,
        Nombre = nombre,
        Rol = rol,
        PasswordHash = passwordHash,
        Activo = true
    };

    /// <summary>
    /// Distribuye las solicitudes cíclicamente por estado y prioridad. Con 25 filas y un ciclo de 6 estados,
    /// Resuelta/Cerrada/Cancelada/Asignada/EnProceso aparecen 4 veces cada uno y Nueva 5 veces — cumple de sobra
    /// los mínimos de la sección 6.3 (>=3 resueltas, >=5 vencidas: toda solicitud en un estado no final queda
    /// vencida en cuanto SEED_FECHA_BASE quede en el pasado, que es el caso normal de uso).
    /// </summary>
    private static List<Solicitud> GenerarSolicitudes(
        Guid tenantId, int cantidad, DateTime fechaBase, Categoria[] categorias, Usuario[] solicitantes, Usuario[] agentes)
    {
        var resultado = new List<Solicitud>(cantidad);
        var year = fechaBase.Year;

        for (var i = 0; i < cantidad; i++)
        {
            var categoria = categorias[i % categorias.Length];
            var prioridad = CicloPrioridades[i % CicloPrioridades.Length];
            var estado = CicloEstados[i % CicloEstados.Length];
            var solicitante = solicitantes[i % solicitantes.Length];
            var fechaCreacion = fechaBase.AddHours(i * 6);
            var fechaLimite = SlaCalculator.CalcularFechaLimite(fechaCreacion, categoria.SlaHoras, prioridad);

            var solicitud = new Solicitud
            {
                Id = Guid.NewGuid(),
                TenantId = tenantId,
                Codigo = $"SOL-{year}-{i + 1:D5}",
                Titulo = $"Solicitud semilla #{i + 1} — {categoria.Nombre}",
                Descripcion = $"Descripción generada automáticamente para los datos semilla de la solicitud número {i + 1}, de la categoría {categoria.Nombre}.",
                CategoriaId = categoria.Id,
                Prioridad = prioridad,
                Estado = estado,
                SolicitanteId = solicitante.Id,
                FechaCreacion = fechaCreacion,
                FechaLimiteSla = fechaLimite
            };

            if (estado != Estado.Nueva)
            {
                solicitud.AgenteId = agentes[i % agentes.Length].Id;
            }

            if (estado is Estado.Resuelta or Estado.Cerrada)
            {
                solicitud.FechaResolucion = fechaCreacion.AddHours(2);
                solicitud.MotivoResolucion = "Se revisó el caso, se aplicó la solución estándar y se confirmó con el solicitante.";
            }

            if (estado == Estado.Cancelada)
            {
                solicitud.MotivoCancelacion = "Solicitud duplicada o ya no aplica según lo indicado por el solicitante.";
            }

            resultado.Add(solicitud);
        }

        return resultado;
    }
}
