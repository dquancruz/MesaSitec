namespace MesaSitec.Dominio.Excepciones;

/// <summary>
/// RN-01: se usa tanto para "no existe" como para "existe pero es de otro tenant" —
/// deliberadamente el mismo resultado, para que el cliente no pueda distinguir los dos casos.
/// </summary>
public sealed class RecursoNoEncontradoException : DominioException
{
    public RecursoNoEncontradoException(string mensaje = "El recurso solicitado no existe.")
        : base(mensaje)
    {
    }

    public override string Codigo => "RECURSO_NO_ENCONTRADO";
    public override int HttpStatus => 404;
}
