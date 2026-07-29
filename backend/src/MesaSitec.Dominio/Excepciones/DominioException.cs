namespace MesaSitec.Dominio.Excepciones;

/// <summary>
/// Excepción base para reglas de negocio violadas. El middleware de la Api la traduce
/// 1:1 a application/problem+json usando Codigo y HttpStatus.
/// </summary>
public abstract class DominioException : Exception
{
    protected DominioException(string mensaje) : base(mensaje)
    {
    }

    public abstract string Codigo { get; }
    public abstract int HttpStatus { get; }
    public virtual IDictionary<string, string[]>? Errores => null;
}
