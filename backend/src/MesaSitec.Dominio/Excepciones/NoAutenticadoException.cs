namespace MesaSitec.Dominio.Excepciones;

/// <summary>Credenciales incorrectas en /auth/login. Token ausente/inválido/expirado se maneja aparte, en el middleware JWT.</summary>
public sealed class NoAutenticadoException : DominioException
{
    public NoAutenticadoException(string mensaje = "Email o contraseña incorrectos.")
        : base(mensaje)
    {
    }

    public override string Codigo => "NO_AUTENTICADO";
    public override int HttpStatus => 401;
}
