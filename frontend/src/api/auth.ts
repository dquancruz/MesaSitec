import { http } from './http'
import type { LoginRequest, LoginResponse, Usuario } from '@/types/auth'

export function login(payload: LoginRequest): Promise<LoginResponse> {
  return http.post<LoginResponse>('/auth/login', payload).then((r) => r.data)
}

export function obtenerPerfil(): Promise<Usuario> {
  return http.get<Usuario>('/me').then((r) => r.data)
}
