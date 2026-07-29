import type { Accion, Estado, Prioridad } from './dominio'
import type { CategoriaResumen } from './categoria'

export interface UsuarioResumen {
  id: string
  nombre: string
}

export interface SolicitudListItem {
  id: string
  codigo: string
  titulo: string
  estado: Estado
  prioridad: Prioridad
  categoria: CategoriaResumen
  agente: UsuarioResumen | null
  fechaCreacion: string
  fechaLimiteSla: string
  vencida: boolean
}

export interface SolicitudDetalle {
  id: string
  codigo: string
  titulo: string
  descripcion: string
  estado: Estado
  prioridad: Prioridad
  categoria: CategoriaResumen
  solicitante: UsuarioResumen
  agente: UsuarioResumen | null
  fechaCreacion: string
  fechaLimiteSla: string
  fechaResolucion: string | null
  motivoResolucion: string | null
  motivoCancelacion: string | null
  vencida: boolean
}

export interface SolicitudesPaginadas {
  items: SolicitudListItem[]
  page: number
  pageSize: number
  total: number
  totalPaginas: number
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
