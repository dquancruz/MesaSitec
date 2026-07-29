import { http } from './http'
import type { Categoria } from '@/types/categoria'

export function listarCategorias(): Promise<Categoria[]> {
  return http.get<Categoria[]>('/categorias').then((r) => r.data)
}
