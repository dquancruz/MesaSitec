using MesaSitec.Dominio.Entidades;

namespace MesaSitec.Aplicacion.Abstracciones;

/// <summary>Implementado en la Api (donde viven los paquetes de JWT); Aplicacion solo conoce el contrato.</summary>
public interface IJwtTokenGenerator
{
    (string Token, int ExpiraEnSegundos) GenerarToken(Usuario usuario);
}
