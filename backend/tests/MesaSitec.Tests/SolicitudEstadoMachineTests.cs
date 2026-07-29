using MesaSitec.Dominio.Enums;
using MesaSitec.Dominio.Excepciones;
using MesaSitec.Dominio.Reglas;
using Xunit;

namespace MesaSitec.Tests;

/// <summary>RN-02: cubre cada fila de la tabla de transiciones, más los casos inválidos.</summary>
public class SolicitudEstadoMachineTests
{
    [Theory]
    [InlineData(Estado.Nueva, Accion.Asignar, Estado.Asignada)]
    [InlineData(Estado.Nueva, Accion.Cancelar, Estado.Cancelada)]
    [InlineData(Estado.Asignada, Accion.Iniciar, Estado.EnProceso)]
    [InlineData(Estado.Asignada, Accion.Asignar, Estado.Asignada)]
    [InlineData(Estado.Asignada, Accion.Cancelar, Estado.Cancelada)]
    [InlineData(Estado.EnProceso, Accion.Resolver, Estado.Resuelta)]
    [InlineData(Estado.EnProceso, Accion.Asignar, Estado.Asignada)]
    [InlineData(Estado.EnProceso, Accion.Cancelar, Estado.Cancelada)]
    [InlineData(Estado.Resuelta, Accion.Cerrar, Estado.Cerrada)]
    [InlineData(Estado.Resuelta, Accion.Reabrir, Estado.EnProceso)]
    public void Aplicar_transicion_valida_devuelve_el_estado_esperado(Estado actual, Accion accion, Estado esperado)
    {
        var resultado = SolicitudEstadoMachine.Aplicar(actual, accion);

        Assert.Equal(esperado, resultado);
        Assert.True(SolicitudEstadoMachine.EsValida(actual, accion));
    }

    [Theory]
    [InlineData(Estado.Nueva, Accion.Resolver)]
    [InlineData(Estado.Nueva, Accion.Iniciar)]
    [InlineData(Estado.Cerrada, Accion.Reabrir)]
    [InlineData(Estado.Cancelada, Accion.Asignar)]
    [InlineData(Estado.Resuelta, Accion.Asignar)]
    public void Aplicar_transicion_invalida_lanza_TransicionInvalidaException(Estado actual, Accion accion)
    {
        var excepcion = Assert.Throws<TransicionInvalidaException>(() => SolicitudEstadoMachine.Aplicar(actual, accion));

        Assert.Equal("TRANSICION_INVALIDA", excepcion.Codigo);
        Assert.Equal(409, excepcion.HttpStatus);
        Assert.False(SolicitudEstadoMachine.EsValida(actual, accion));
    }

    [Theory]
    [InlineData(Estado.Cerrada)]
    [InlineData(Estado.Cancelada)]
    public void Estados_finales_no_admiten_ninguna_accion(Estado estadoFinal)
    {
        foreach (var accion in Enum.GetValues<Accion>())
        {
            Assert.False(SolicitudEstadoMachine.EsValida(estadoFinal, accion));
        }
    }
}
