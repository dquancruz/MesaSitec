namespace MesaSitec.Api.Middleware;

/// <summary>Slug de URL y título humano para cada `codigo` de error de la sección 6.1.</summary>
internal static class ErrorMetadata
{
    public static (string Slug, string Titulo) Para(string codigo) => codigo switch
    {
        "NO_AUTENTICADO" => ("no-autenticado", "No autenticado"),
        "OPERACION_NO_PERMITIDA" => ("operacion-no-permitida", "Operación no permitida"),
        "RECURSO_NO_ENCONTRADO" => ("recurso-no-encontrado", "Recurso no encontrado"),
        "TRANSICION_INVALIDA" => ("transicion-invalida", "Transición inválida"),
        "AGENTE_INVALIDO" => ("agente-invalido", "Agente inválido"),
        "MOTIVO_REQUERIDO" => ("motivo-requerido", "Motivo requerido"),
        "PARAMETRO_INVALIDO" => ("parametro-invalido", "Parámetro inválido"),
        "VALIDACION" => ("validacion", "Error de validación"),
        _ => ("error-interno", "Error interno")
    };
}
