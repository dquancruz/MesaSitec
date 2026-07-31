import type { Accion, Estado, Prioridad } from './dominio'
import type { components } from './api-generated'

export type UsuarioResumen = components['schemas']['UsuarioResumenDto']

/**
 * `agente` sale del generado como opcional (`agente?:`), no como `| null`: el esquema OpenAPI 3.0 no
 * permite declarar "nullable" junto a un `$ref` a otro schema, así que Swashbuckle no tiene forma de
 * expresar "UsuarioResumenDto, pero puede venir en null" — es una limitación conocida de OpenAPI 3.0,
 * no un error del generador. En la práctica el backend siempre serializa la clave (nunca la omite;
 * ver `SolicitudService.MapearListItem`), así que se corrige aquí a lo que realmente pasa por la red.
 */
type ConAgenteNullable<T extends { agente?: unknown }> = Omit<T, 'agente'> & { agente: UsuarioResumen | null }

export type SolicitudListItem = ConAgenteNullable<components['schemas']['SolicitudListItemDto']>

export type SolicitudDetalle = ConAgenteNullable<components['schemas']['SolicitudDetalleDto']>

export type SolicitudesPaginadas = Omit<components['schemas']['SolicitudesPaginadasDto'], 'items'> & {
  items: SolicitudListItem[]
}

export interface SolicitudesFiltro {
  estado?: Estado
  prioridad?: Prioridad
  categoriaId?: string
  agenteId?: string
  q?: string
  vencidas?: boolean
  page: number
  pageSize: number
  sort?: string
}

/**
 * Las tres siguientes se mantienen a mano en vez de derivarlas de `components['schemas']`: al ser
 * records de C# (no clases con propiedades `required`), Swashbuckle no les genera un array `required`
 * y todo sale opcional en el esquema — perdería exactamente el valor que se busca al generar tipos.
 * Como además estos objetos los arma el propio frontend (con validación previa) para *enviarlos*, y no
 * los recibe del servidor, no hay ganancia real en derivarlos del OpenAPI.
 */
export interface CrearSolicitudRequest {
  titulo: string
  descripcion: string
  categoriaId: string
  prioridad: Prioridad
}

export type EditarSolicitudRequest = CrearSolicitudRequest

export interface TransicionRequest {
  accion: Accion
  agenteId?: string
  motivo?: string
}
