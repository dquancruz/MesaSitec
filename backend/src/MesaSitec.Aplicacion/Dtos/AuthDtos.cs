using MesaSitec.Dominio.Enums;

namespace MesaSitec.Aplicacion.Dtos;

public sealed record LoginRequestDto(string Email, string Password);

public sealed class UsuarioDto
{
    public required Guid Id { get; init; }
    public required string Nombre { get; init; }
    public required string Email { get; init; }
    public required Rol Rol { get; init; }
    public required Guid TenantId { get; init; }
    public required string TenantNombre { get; init; }
}

public sealed class LoginResponseDto
{
    public required string AccessToken { get; init; }
    public required int ExpiraEn { get; init; }
    public required UsuarioDto Usuario { get; init; }
}
