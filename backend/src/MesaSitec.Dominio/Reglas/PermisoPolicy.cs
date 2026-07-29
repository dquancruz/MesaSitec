using MesaSitec.Dominio.Enums;

namespace MesaSitec.Dominio.Reglas;

/// <summary>RN-03: matriz de permisos por rol, como funciones puras testeables sin levantar la app.</summary>
public static class PermisoPolicy
{
    public static bool PuedeListarTodas(Rol rol) => rol is Rol.Admin or Rol.Agente;

    public static bool PuedeVerDetalle(Rol rol, bool esPropia) => rol is Rol.Admin or Rol.Agente || esPropia;

    public static bool PuedeCrear(Rol rol) => true;

    public static bool PuedeEditar(Rol rol, bool esPropia, Estado estado) => rol switch
    {
        Rol.Admin or Rol.Agente => true,
        Rol.Solicitante => esPropia && estado == Estado.Nueva,
        _ => false
    };

    public static bool PuedeEjecutarAccion(Rol rol, Accion accion, bool esPropia) => accion switch
    {
        Accion.Asignar or Accion.Iniciar or Accion.Resolver or Accion.Reabrir => rol is Rol.Admin or Rol.Agente,
        Accion.Cerrar => rol is Rol.Admin or Rol.Agente || (rol == Rol.Solicitante && esPropia),
        Accion.Cancelar => rol == Rol.Admin,
        _ => false
    };
}
