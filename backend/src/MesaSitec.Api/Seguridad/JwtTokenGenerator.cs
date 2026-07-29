using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MesaSitec.Aplicacion.Abstracciones;
using MesaSitec.Dominio.Entidades;
using Microsoft.IdentityModel.Tokens;

namespace MesaSitec.Api.Seguridad;

/// <summary>HS256, secreto desde configuración (env var Jwt__Secret), expiración configurable (default 8h).</summary>
public class JwtTokenGenerator : IJwtTokenGenerator
{
    private readonly IConfiguration _configuration;

    public JwtTokenGenerator(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, int ExpiraEnSegundos) GenerarToken(Usuario usuario)
    {
        var secret = _configuration["Jwt:Secret"]
            ?? throw new InvalidOperationException("Falta configurar Jwt:Secret.");
        var horas = double.TryParse(_configuration["Jwt:ExpirationHours"], out var h) ? h : 8;

        var claims = new[]
        {
            new Claim("sub", usuario.Id.ToString()),
            new Claim("tenantId", usuario.TenantId.ToString()),
            new Claim("rol", usuario.Rol.ToString()),
            new Claim("email", usuario.Email)
        };

        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);
        var expiracion = TimeSpan.FromHours(horas);

        var token = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.Add(expiracion),
            signingCredentials: credenciales);

        var tokenSerializado = new JwtSecurityTokenHandler().WriteToken(token);
        return (tokenSerializado, (int)expiracion.TotalSeconds);
    }
}
