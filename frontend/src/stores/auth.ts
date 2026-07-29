import { defineStore } from 'pinia'
import { computed, ref } from 'vue'
import type { Usuario } from '@/types/auth'
import { login as loginRequest, obtenerPerfil } from '@/api/auth'
import { TOKEN_STORAGE_KEY } from '@/api/http'

const USUARIO_STORAGE_KEY = 'mesasitec.usuario'

function cargarUsuarioGuardado(): Usuario | null {
  const guardado = localStorage.getItem(USUARIO_STORAGE_KEY)
  if (!guardado) return null
  try {
    return JSON.parse(guardado) as Usuario
  } catch {
    return null
  }
}

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string | null>(localStorage.getItem(TOKEN_STORAGE_KEY))
  const usuario = ref<Usuario | null>(cargarUsuarioGuardado())

  const estaAutenticado = computed(() => token.value !== null)

  function guardarSesion(nuevoToken: string, nuevoUsuario: Usuario) {
    token.value = nuevoToken
    usuario.value = nuevoUsuario
    localStorage.setItem(TOKEN_STORAGE_KEY, nuevoToken)
    localStorage.setItem(USUARIO_STORAGE_KEY, JSON.stringify(nuevoUsuario))
  }

  async function iniciarSesion(email: string, password: string): Promise<void> {
    const respuesta = await loginRequest({ email, password })
    guardarSesion(respuesta.accessToken, respuesta.usuario)
  }

  async function refrescarPerfil(): Promise<void> {
    if (!token.value) return
    usuario.value = await obtenerPerfil()
    localStorage.setItem(USUARIO_STORAGE_KEY, JSON.stringify(usuario.value))
  }

  function cerrarSesion(): void {
    token.value = null
    usuario.value = null
    localStorage.removeItem(TOKEN_STORAGE_KEY)
    localStorage.removeItem(USUARIO_STORAGE_KEY)
  }

  return { token, usuario, estaAutenticado, iniciarSesion, refrescarPerfil, cerrarSesion }
})
