namespace MesaSitec.Dominio.Excepciones;

/// <summary>Errores de validación de campos (título, descripción, categoría, etc.).</summary>
public sealed class ValidacionException : DominioException
{
    private readonly IDictionary<string, string[]> _errores;

    public ValidacionException(IDictionary<string, string[]> errores)
        : base("Error de validación de campos.")
    {
        _errores = errores;
    }

    public override string Codigo => "VALIDACION";
    public override int HttpStatus => 422;
    public override IDictionary<string, string[]>? Errores => _errores;
}
