using MesaSitec.Dominio.Enums;
using MesaSitec.Dominio.Reglas;
using Xunit;

namespace MesaSitec.Tests;

/// <summary>RN-04: cálculo del plazo de SLA y determinación de vencimiento.</summary>
public class SlaCalculatorTests
{
    [Fact]
    public void Categoria_Incidente_8h_con_prioridad_Critica_vence_a_las_4_horas()
    {
        var creacion = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc);

        var limite = SlaCalculator.CalcularFechaLimite(creacion, slaHoras: 8, Prioridad.Critica);

        Assert.Equal(creacion.AddHours(4), limite);
    }

    [Fact]
    public void Categoria_Consulta_24h_con_prioridad_Baja_vence_a_las_48_horas()
    {
        var creacion = new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc);

        var limite = SlaCalculator.CalcularFechaLimite(creacion, slaHoras: 24, Prioridad.Baja);

        Assert.Equal(creacion.AddHours(48), limite);
    }

    [Theory]
    [InlineData(Prioridad.Critica, 0.5)]
    [InlineData(Prioridad.Alta, 0.75)]
    [InlineData(Prioridad.Media, 1.0)]
    [InlineData(Prioridad.Baja, 2.0)]
    public void Factor_de_prioridad_se_aplica_correctamente_sobre_el_sla_base(Prioridad prioridad, double factorEsperado)
    {
        var creacion = new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc);
        const int slaHoras = 10;

        var limite = SlaCalculator.CalcularFechaLimite(creacion, slaHoras, prioridad);

        Assert.Equal(creacion.AddHours(slaHoras * factorEsperado), limite);
    }

    [Fact]
    public void Solicitud_no_final_con_fecha_limite_pasada_esta_vencida()
    {
        var limite = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var ahora = limite.AddHours(1);

        Assert.True(SlaCalculator.EstaVencida(limite, Estado.EnProceso, ahora));
    }

    [Theory]
    [InlineData(Estado.Resuelta)]
    [InlineData(Estado.Cerrada)]
    [InlineData(Estado.Cancelada)]
    public void Solicitud_en_estado_final_nunca_esta_vencida_aunque_la_fecha_limite_ya_paso(Estado estadoFinal)
    {
        var limite = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var ahora = limite.AddHours(1);

        Assert.False(SlaCalculator.EstaVencida(limite, estadoFinal, ahora));
    }

    [Fact]
    public void Solicitud_no_esta_vencida_si_la_fecha_limite_aun_no_paso()
    {
        var limite = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var ahora = limite.AddHours(-1);

        Assert.False(SlaCalculator.EstaVencida(limite, Estado.Nueva, ahora));
    }
}
