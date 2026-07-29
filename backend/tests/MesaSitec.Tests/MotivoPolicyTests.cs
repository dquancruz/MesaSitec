using MesaSitec.Dominio.Enums;
using MesaSitec.Dominio.Reglas;
using Xunit;

namespace MesaSitec.Tests;

/// <summary>RN-06: longitud mínima del motivo según la acción.</summary>
public class MotivoPolicyTests
{
    [Fact]
    public void Resolver_exige_al_menos_20_caracteres()
    {
        Assert.False(MotivoPolicy.EsValido(Accion.Resolver, "muy corto"));
        Assert.True(MotivoPolicy.EsValido(Accion.Resolver, "Se restableció el acceso del usuario correctamente."));
    }

    [Fact]
    public void Cancelar_exige_al_menos_10_caracteres()
    {
        Assert.False(MotivoPolicy.EsValido(Accion.Cancelar, "corto"));
        Assert.True(MotivoPolicy.EsValido(Accion.Cancelar, "Duplicada de otra solicitud."));
    }

    [Fact]
    public void Motivo_nulo_o_vacio_es_invalido_para_resolver_y_cancelar()
    {
        Assert.False(MotivoPolicy.EsValido(Accion.Resolver, null));
        Assert.False(MotivoPolicy.EsValido(Accion.Cancelar, ""));
    }

    [Theory]
    [InlineData(Accion.Asignar)]
    [InlineData(Accion.Iniciar)]
    [InlineData(Accion.Cerrar)]
    [InlineData(Accion.Reabrir)]
    public void Otras_acciones_no_requieren_motivo(Accion accion)
    {
        Assert.True(MotivoPolicy.EsValido(accion, null));
    }
}
