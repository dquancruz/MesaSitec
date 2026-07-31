import type { components } from './api-generated'

export type Rol = components['schemas']['Rol']

export type Prioridad = components['schemas']['Prioridad']

export type Estado = components['schemas']['Estado']

/**
 * A diferencia de Rol/Prioridad/Estado, Accion no tiene un schema en el OpenAPI generado: en el
 * backend `TransicionRequestDto.Accion` es un `string` plano (se parsea a un enum recién dentro de
 * `SolicitudService`), así que Swagger no documenta los valores posibles. Se mantiene a mano,
 * reflejando la sección 6.2 del enunciado.
 */
export type Accion = 'asignar' | 'iniciar' | 'resolver' | 'cerrar' | 'reabrir' | 'cancelar'
