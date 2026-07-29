using MesaSitec.Dominio.Enums;

namespace MesaSitec.Dominio.Excepciones;

public sealed class TransicionInvalidaException : DominioException
{
    public TransicionInvalidaException(Estado estadoActual, Accion accion)
        : base($"No se puede aplicar '{FormatoAccion(accion)}' sobre una solicitud en estado '{estadoActual}'.")
    {
    }

    public TransicionInvalidaException(Estado estadoActual, string accionDesconocida)
        : base($"'{accionDesconocida}' no es una acción reconocida para una solicitud en estado '{estadoActual}'.")
    {
    }

    public override string Codigo => "TRANSICION_INVALIDA";
    public override int HttpStatus => 409;

    private static string FormatoAccion(Accion accion) => accion.ToString().ToLowerInvariant();
}
