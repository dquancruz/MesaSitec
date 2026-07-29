import { http } from './http'
import type { AgenteResumen } from '@/types/usuario'

/** Endpoint adicional fuera del contrato original — ver DECISIONES.md. */
export function listarAgentes(): Promise<AgenteResumen[]> {
  return http.get<AgenteResumen[]>('/usuarios/agentes').then((r) => r.data)
}
