using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Aplicacion.Dtos;
using MesaSitec.Dominio.Entidades;
using MesaSitec.Dominio.Excepciones;
using Microsoft.EntityFrameworkCore;

namespace MesaSitec.Aplicacion.Servicios;

public class AuthService
{
    private readonly IAppDbContext _db;
    private readonly IJwtTokenGenerator _tokenGenerator;

    public AuthService(IAppDbContext db, IJwtTokenGenerator tokenGenerator)
    {
        _db = db;
        _tokenGenerator = tokenGenerator;
    }

    /// <summary>
    /// La búsqueda por email es intencionalmente global (sin filtro de tenant): antes de emitir el token
    /// todavía no hay un tenant "actual", y el email es único a nivel global (ver modelo de datos).
    /// </summary>
    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken ct)
    {
        var usuario = await _db.Usuarios
            .Include(u => u.Tenant)
            .FirstOrDefaultAsync(u => u.Email == request.Email, ct);

        if (usuario is null || !usuario.Activo || !BCrypt.Net.BCrypt.Verify(request.Password, usuario.PasswordHash))
        {
            throw new NoAutenticadoException();
        }

        var (token, expiraEnSegundos) = _tokenGenerator.GenerarToken(usuario);

        return new LoginResponseDto
        {
            AccessToken = token,
            ExpiraEn = expiraEnSegundos,
            Usuario = MapearUsuario(usuario)
        };
    }

    public static UsuarioDto MapearUsuario(Usuario usuario) => new()
    {
        Id = usuario.Id,
        Nombre = usuario.Nombre,
        Email = usuario.Email,
        Rol = usuario.Rol,
        TenantId = usuario.TenantId,
        TenantNombre = usuario.Tenant?.Nombre ?? string.Empty
    };
}
