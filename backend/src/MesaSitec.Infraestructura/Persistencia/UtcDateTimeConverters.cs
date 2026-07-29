using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace MesaSitec.Infraestructura.Persistencia;

/// <summary>
/// SQLite no conserva DateTimeKind: todo lo que EF Core lee vuelve con Kind=Unspecified, y
/// System.Text.Json entonces omite el sufijo 'Z' al serializar (viola la sección 6: "fechas en
/// ISO-8601 UTC con sufijo Z"). Todas las fechas del dominio son UTC por construcción, así que
/// re-etiquetamos el Kind al leer, sin tocar el valor.
/// </summary>
internal sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter() : base(
        v => v,
        v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
    {
    }
}

internal sealed class NullableUtcDateTimeConverter : ValueConverter<DateTime?, DateTime?>
{
    public NullableUtcDateTimeConverter() : base(
        v => v,
        v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v)
    {
    }
}
