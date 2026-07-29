namespace MesaSitec.Dominio.Excepciones;

public sealed class OperacionNoPermitidaException : DominioException
{
    public OperacionNoPermitidaException(string mensaje = "Tu rol no permite esta operación.")
        : base(mensaje)
    {
    }

    public override string Codigo => "OPERACION_NO_PERMITIDA";
    public override int HttpStatus => 403;
}
