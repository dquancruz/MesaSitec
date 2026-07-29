using MesaSitec.Dominio.Enums;

namespace MesaSitec.Api.Controllers;

public class SolicitudesQueryParams
{
    public Estado? Estado { get; set; }
    public Prioridad? Prioridad { get; set; }
    public Guid? CategoriaId { get; set; }
    public Guid? AgenteId { get; set; }
    public string? Q { get; set; }
    public bool? Vencidas { get; set; }
    public int? Page { get; set; }
    public int? PageSize { get; set; }
    public string? Sort { get; set; }
}
