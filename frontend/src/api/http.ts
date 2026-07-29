import axios from 'axios'
import type { AxiosError } from 'axios'

export const TOKEN_STORAGE_KEY = 'mesasitec.accessToken'

const baseURL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5080/api/v1'

/**
 * Módulo cliente HTTP único: inyecta el token en cada petición y redirige a /login ante un 401.
 * Lee/escribe el token directamente en localStorage (en vez de importar el store de Pinia) para
 * evitar una dependencia circular entre este módulo y `stores/auth.ts`.
 */
export const http = axios.create({ baseURL })

http.interceptors.request.use((config) => {
  const token = localStorage.getItem(TOKEN_STORAGE_KEY)
  if (token) {
    config.headers.set('Authorization', `Bearer ${token}`)
  }
  return config
})

http.interceptors.response.use(
  (response) => response,
  (error: AxiosError) => {
    if (error.response?.status === 401) {
      localStorage.removeItem(TOKEN_STORAGE_KEY)
      if (window.location.pathname !== '/login') {
        window.location.href = '/login'
      }
    }
    return Promise.reject(error)
  },
)
