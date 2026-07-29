using MesaSitec.Dominio.Enums;
using MesaSitec.Dominio.Reglas;
using Xunit;

namespace MesaSitec.Tests;

/// <summary>RN-03: matriz de permisos por rol de la sección 4.</summary>
public class PermisoPolicyTests
{
    [Theory]
    [InlineData(Rol.Admin, true)]
    [InlineData(Rol.Agente, true)]
    [InlineData(Rol.Solicitante, false)]
    public void Solo_Admin_y_Agente_pueden_listar_todas_las_solicitudes(Rol rol, bool esperado)
    {
        Assert.Equal(esperado, PermisoPolicy.PuedeListarTodas(rol));
    }

    [Fact]
    public void Solicitante_solo_puede_ver_el_detalle_de_sus_propias_solicitudes()
    {
        Assert.True(PermisoPolicy.PuedeVerDetalle(Rol.Solicitante, esPropia: true));
        Assert.False(PermisoPolicy.PuedeVerDetalle(Rol.Solicitante, esPropia: false));
    }

    [Fact]
    public void Admin_y_Agente_pueden_ver_el_detalle_de_cualquier_solicitud_de_su_organizacion()
    {
        Assert.True(PermisoPolicy.PuedeVerDetalle(Rol.Admin, esPropia: false));
        Assert.True(PermisoPolicy.PuedeVerDetalle(Rol.Agente, esPropia: false));
    }

    [Fact]
    public void Solicitante_solo_edita_propias_y_solo_en_estado_Nueva()
    {
        Assert.True(PermisoPolicy.PuedeEditar(Rol.Solicitante, esPropia: true, Estado.Nueva));
        Assert.False(PermisoPolicy.PuedeEditar(Rol.Solicitante, esPropia: true, Estado.Asignada));
        Assert.False(PermisoPolicy.PuedeEditar(Rol.Solicitante, esPropia: false, Estado.Nueva));
    }

    [Theory]
    [InlineData(Estado.Nueva)]
    [InlineData(Estado.EnProceso)]
    [InlineData(Estado.Resuelta)]
    public void Admin_y_Agente_pueden_editar_en_cualquier_estado(Estado estado)
    {
        Assert.True(PermisoPolicy.PuedeEditar(Rol.Admin, esPropia: false, estado));
        Assert.True(PermisoPolicy.PuedeEditar(Rol.Agente, esPropia: false, estado));
    }

    [Theory]
    [InlineData(Accion.Asignar)]
    [InlineData(Accion.Iniciar)]
    [InlineData(Accion.Resolver)]
    [InlineData(Accion.Reabrir)]
    public void Solicitante_no_puede_ejecutar_acciones_operativas(Accion accion)
    {
        Assert.False(PermisoPolicy.PuedeEjecutarAccion(Rol.Solicitante, accion, esPropia: true));
    }

    [Fact]
    public void Solicitante_puede_cerrar_solo_su_propia_solicitud()
    {
        Assert.True(PermisoPolicy.PuedeEjecutarAccion(Rol.Solicitante, Accion.Cerrar, esPropia: true));
        Assert.False(PermisoPolicy.PuedeEjecutarAccion(Rol.Solicitante, Accion.Cerrar, esPropia: false));
    }

    [Fact]
    public void Solo_Admin_puede_cancelar()
    {
        Assert.True(PermisoPolicy.PuedeEjecutarAccion(Rol.Admin, Accion.Cancelar, esPropia: false));
        Assert.False(PermisoPolicy.PuedeEjecutarAccion(Rol.Agente, Accion.Cancelar, esPropia: false));
        Assert.False(PermisoPolicy.PuedeEjecutarAccion(Rol.Solicitante, Accion.Cancelar, esPropia: true));
    }
}
