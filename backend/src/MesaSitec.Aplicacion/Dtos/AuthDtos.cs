using MesaSitec.Dominio.Enums;

namespace MesaSitec.Aplicacion.Dtos;

public sealed record LoginRequestDto(string Email, string Password);

public sealed class UsuarioDto
{
    public Guid Id { get; init; }
    public string Nombre { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public Rol Rol { get; init; }
    public Guid TenantId { get; init; }
    public string TenantNombre { get; init; } = string.Empty;
}

public sealed class LoginResponseDto
{
    public string AccessToken { get; init; } = string.Empty;
    public int ExpiraEn { get; init; }
    public UsuarioDto Usuario { get; init; } = null!;
}
