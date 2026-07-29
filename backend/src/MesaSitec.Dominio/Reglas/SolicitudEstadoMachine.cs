using MesaSitec.Dominio.Enums;
using MesaSitec.Dominio.Excepciones;

namespace MesaSitec.Dominio.Reglas;

/// <summary>RN-02: única fuente de verdad para las transiciones válidas de una Solicitud.</summary>
public static class SolicitudEstadoMachine
{
    private static readonly IReadOnlyDictionary<Estado, IReadOnlyDictionary<Accion, Estado>> Transiciones =
        new Dictionary<Estado, IReadOnlyDictionary<Accion, Estado>>
        {
            [Estado.Nueva] = new Dictionary<Accion, Estado>
            {
                [Accion.Asignar] = Estado.Asignada,
                [Accion.Cancelar] = Estado.Cancelada
            },
            [Estado.Asignada] = new Dictionary<Accion, Estado>
            {
                [Accion.Iniciar] = Estado.EnProceso,
                [Accion.Asignar] = Estado.Asignada,
                [Accion.Cancelar] = Estado.Cancelada
            },
            [Estado.EnProceso] = new Dictionary<Accion, Estado>
            {
                [Accion.Resolver] = Estado.Resuelta,
                [Accion.Asignar] = Estado.Asignada,
                [Accion.Cancelar] = Estado.Cancelada
            },
            [Estado.Resuelta] = new Dictionary<Accion, Estado>
            {
                [Accion.Cerrar] = Estado.Cerrada,
                [Accion.Reabrir] = Estado.EnProceso
            },
            [Estado.Cerrada] = new Dictionary<Accion, Estado>(),
            [Estado.Cancelada] = new Dictionary<Accion, Estado>()
        };

    public static bool EsValida(Estado actual, Accion accion) =>
        Transiciones.TryGetValue(actual, out var acciones) && acciones.ContainsKey(accion);

    /// <summary>Devuelve el estado resultante o lanza TransicionInvalidaException (409, TRANSICION_INVALIDA).</summary>
    public static Estado Aplicar(Estado actual, Accion accion)
    {
        if (!Transiciones.TryGetValue(actual, out var acciones) || !acciones.TryGetValue(accion, out var siguiente))
        {
            throw new TransicionInvalidaException(actual, accion);
        }

        return siguiente;
    }
}
