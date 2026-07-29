using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Aplicacion.Dtos;
using Microsoft.EntityFrameworkCore;

namespace MesaSitec.Aplicacion.Servicios;

public class CategoriaService
{
    private readonly IAppDbContext _db;

    public CategoriaService(IAppDbContext db)
    {
        _db = db;
    }

    /// <summary>El filtro de tenant ya está aplicado a nivel de DbContext (RN-01); aquí solo se filtra por activa.</summary>
    public async Task<List<CategoriaDto>> ListarActivasAsync(CancellationToken ct)
    {
        return await _db.Categorias
            .Where(c => c.Activo)
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaDto { Id = c.Id, Nombre = c.Nombre, SlaHoras = c.SlaHoras })
            .ToListAsync(ct);
    }
}
