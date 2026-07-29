namespace MesaSitec.Aplicacion.Dtos;

public sealed class CategoriaDto
{
    public Guid Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public int SlaHoras { get; init; }
}
