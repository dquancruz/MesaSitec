using MesaSitec.Dominio.Enums;

namespace MesaSitec.Dominio.Reglas;

/// <summary>RN-06: longitud mínima del motivo según la acción de cierre.</summary>
public static class MotivoPolicy
{
    public const int MinimoResolver = 20;
    public const int MinimoCancelar = 10;

    public static bool EsValido(Accion accion, string? motivo) => accion switch
    {
        Accion.Resolver => !string.IsNullOrWhiteSpace(motivo) && motivo.Trim().Length >= MinimoResolver,
        Accion.Cancelar => !string.IsNullOrWhiteSpace(motivo) && motivo.Trim().Length >= MinimoCancelar,
        _ => true
    };
}
