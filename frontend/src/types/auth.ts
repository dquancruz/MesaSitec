import type { components } from './api-generated'

export type Usuario = components['schemas']['UsuarioDto']

/**
 * LoginRequestDto no queda con propiedades `required` en el schema generado: Swashbuckle no infiere
 * "requerido" para los parámetros posicionales de un record de C#, solo para propiedades con el
 * modificador `required`. Como este objeto lo construye el propio formulario de login (que ya
 * garantiza ambos campos antes de enviar), se mantiene a mano en vez de derivarlo del generado.
 */
export interface LoginRequest {
  email: string
  password: string
}

export type LoginResponse = components['schemas']['LoginResponseDto']
