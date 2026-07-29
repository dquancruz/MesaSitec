namespace MesaSitec.Dominio.Excepciones;

/// <summary>Parámetros de query fuera de rango (page &lt; 1, pageSize &gt; 100, etc.).</summary>
public sealed class ParametroInvalidoException : DominioException
{
    public ParametroInvalidoException(string mensaje) : base(mensaje)
    {
    }

    public override string Codigo => "PARAMETRO_INVALIDO";
    public override int HttpStatus => 400;
}
