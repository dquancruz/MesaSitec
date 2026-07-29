import { defineStore } from 'pinia'
import { ref } from 'vue'

export type TipoToast = 'exito' | 'error'

export const useToastStore = defineStore('toast', () => {
  const mensaje = ref<string | null>(null)
  const tipo = ref<TipoToast>('error')
  let temporizador: ReturnType<typeof setTimeout> | null = null

  function mostrar(nuevoMensaje: string, nuevoTipo: TipoToast = 'error'): void {
    mensaje.value = nuevoMensaje
    tipo.value = nuevoTipo
    if (temporizador) {
      clearTimeout(temporizador)
    }
    temporizador = setTimeout(() => {
      mensaje.value = null
    }, 4000)
  }

  function ocultar(): void {
    mensaje.value = null
  }

  return { mensaje, tipo, mostrar, ocultar }
})
