using MesaSitec.Dominio.Enums;

namespace MesaSitec.Dominio.Reglas;

/// <summary>RN-04: cálculo del plazo de atención. Puro — recibe la fecha de creación como parámetro, nunca lee el reloj.</summary>
public static class SlaCalculator
{
    private static readonly IReadOnlyDictionary<Prioridad, double> Factores = new Dictionary<Prioridad, double>
    {
        [Prioridad.Critica] = 0.5,
        [Prioridad.Alta] = 0.75,
        [Prioridad.Media] = 1.0,
        [Prioridad.Baja] = 2.0
    };

    private static readonly Estado[] EstadosFinales = { Estado.Resuelta, Estado.Cerrada, Estado.Cancelada };

    public static DateTime CalcularFechaLimite(DateTime fechaCreacionUtc, int slaHoras, Prioridad prioridad)
    {
        var horasAjustadas = slaHoras * Factores[prioridad];
        return fechaCreacionUtc.AddHours(horasAjustadas);
    }

    public static bool EstaVencida(DateTime fechaLimiteSlaUtc, Estado estado, DateTime ahoraUtc) =>
        fechaLimiteSlaUtc < ahoraUtc && !EstadosFinales.Contains(estado);
}
