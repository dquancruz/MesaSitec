import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { SolicitudesFiltro, SolicitudesPaginadas } from '@/types/solicitud'
import { listarSolicitudes } from '@/api/solicitudes'
import { mensajeDeError } from '@/api/errores'

const FILTRO_INICIAL: SolicitudesFiltro = {
  page: 1,
  pageSize: 20,
  sort: '-fechaCreacion',
}

export const useSolicitudesStore = defineStore('solicitudes', () => {
  const filtro = ref<SolicitudesFiltro>({ ...FILTRO_INICIAL })
  const resultado = ref<SolicitudesPaginadas | null>(null)
  const cargando = ref(false)
  const error = ref<string | null>(null)

  async function cargar(): Promise<void> {
    cargando.value = true
    error.value = null
    try {
      resultado.value = await listarSolicitudes(filtro.value)
    } catch (e) {
      error.value = mensajeDeError(e, 'No se pudieron cargar las solicitudes.')
    } finally {
      cargando.value = false
    }
  }

  /** Cambiar cualquier filtro reinicia la paginación a la página 1, salvo que la página sea justamente lo que se está cambiando. */
  function actualizarFiltro(parcial: Partial<SolicitudesFiltro>): void {
    filtro.value = { ...filtro.value, ...parcial, page: parcial.page ?? 1 }
  }

  function limpiarFiltros(): void {
    filtro.value = { ...FILTRO_INICIAL }
  }

  return { filtro, resultado, cargando, error, cargar, actualizarFiltro, limpiarFiltros }
})
