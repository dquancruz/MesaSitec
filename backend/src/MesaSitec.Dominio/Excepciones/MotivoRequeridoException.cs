namespace MesaSitec.Dominio.Excepciones;

/// <summary>RN-06: resolver exige >=20 caracteres, cancelar exige >=10.</summary>
public sealed class MotivoRequeridoException : DominioException
{
    public MotivoRequeridoException(string mensaje) : base(mensaje)
    {
    }

    public override string Codigo => "MOTIVO_REQUERIDO";
    public override int HttpStatus => 422;
}
