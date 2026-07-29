import { http } from './http'
import type {
  CrearSolicitudRequest,
  EditarSolicitudRequest,
  SolicitudDetalle,
  SolicitudesFiltro,
  SolicitudesPaginadas,
  TransicionRequest,
} from '@/types/solicitud'

function construirParametros(filtro: SolicitudesFiltro): Record<string, string | number | boolean> {
  const params: Record<string, string | number | boolean> = {
    page: filtro.page,
    pageSize: filtro.pageSize,
  }

  if (filtro.estado) params.estado = filtro.estado
  if (filtro.prioridad) params.prioridad = filtro.prioridad
  if (filtro.categoriaId) params.categoriaId = filtro.categoriaId
  if (filtro.agenteId) params.agenteId = filtro.agenteId
  if (filtro.q) params.q = filtro.q
  if (filtro.vencidas !== undefined) params.vencidas = filtro.vencidas
  if (filtro.sort) params.sort = filtro.sort

  return params
}

export function listarSolicitudes(filtro: SolicitudesFiltro): Promise<SolicitudesPaginadas> {
  return http
    .get<SolicitudesPaginadas>('/solicitudes', { params: construirParametros(filtro) })
    .then((r) => r.data)
}

export function obtenerSolicitud(id: string): Promise<SolicitudDetalle> {
  return http.get<SolicitudDetalle>(`/solicitudes/${id}`).then((r) => r.data)
}

export function crearSolicitud(payload: CrearSolicitudRequest): Promise<SolicitudDetalle> {
  return http.post<SolicitudDetalle>('/solicitudes', payload).then((r) => r.data)
}

export function editarSolicitud(id: string, payload: EditarSolicitudRequest): Promise<SolicitudDetalle> {
  return http.put<SolicitudDetalle>(`/solicitudes/${id}`, payload).then((r) => r.data)
}

export function ejecutarTransicion(id: string, payload: TransicionRequest): Promise<SolicitudDetalle> {
  return http.post<SolicitudDetalle>(`/solicitudes/${id}/transiciones`, payload).then((r) => r.data)
}
