namespace MesaSitec.Aplicacion.Dtos;

public sealed class CategoriaDto
{
    public required Guid Id { get; init; }
    public required string Nombre { get; init; }
    public required int SlaHoras { get; init; }
}
