namespace MesaSitec.Dominio.Excepciones;

/// <summary>RN-05: el agenteId debe existir, estar activo, ser del mismo tenant y tener rol Agente o Admin.</summary>
public sealed class AgenteInvalidoException : DominioException
{
    public AgenteInvalidoException(string mensaje = "El agente indicado no es válido para esta organización.")
        : base(mensaje)
    {
    }

    public override string Codigo => "AGENTE_INVALIDO";
    public override int HttpStatus => 422;
}
