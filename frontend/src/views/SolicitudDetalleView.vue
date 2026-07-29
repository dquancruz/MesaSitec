<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useToastStore } from '@/stores/toast'
import { ejecutarTransicion, obtenerSolicitud } from '@/api/solicitudes'
import { listarAgentes } from '@/api/usuarios'
import { mensajeDeError } from '@/api/errores'
import { accionesDisponibles, puedeEditar } from '@/utils/acciones'
import AccionModal from '@/components/AccionModal.vue'
import type { SolicitudDetalle } from '@/types/solicitud'
import type { Accion } from '@/types/dominio'
import type { AgenteResumen } from '@/types/usuario'

const props = defineProps<{ id: string }>()

const router = useRouter()
const auth = useAuthStore()
const toast = useToastStore()

const solicitud = ref<SolicitudDetalle | null>(null)
const cargando = ref(true)
const error = ref<string | null>(null)

const agentes = ref<AgenteResumen[]>([])
const accionActiva = ref<Accion | null>(null)
const enviandoAccion = ref(false)
const errorModal = ref<string | null>(null)

const esPropia = computed(
  () => solicitud.value !== null && solicitud.value.solicitante.id === auth.usuario?.id,
)

const accionesVisibles = computed<Accion[]>(() => {
  if (!solicitud.value || !auth.usuario) return []
  return accionesDisponibles(solicitud.value.estado, auth.usuario.rol, esPropia.value)
})

const puedeEditarSolicitud = computed(() => {
  if (!solicitud.value || !auth.usuario) return false
  return puedeEditar(auth.usuario.rol, esPropia.value, solicitud.value.estado)
})

const motivoMostrado = computed(
  () => solicitud.value?.motivoResolucion ?? solicitud.value?.motivoCancelacion ?? null,
)

function formatearFecha(iso: string | null): string {
  if (!iso) return '—'
  return new Date(iso).toLocaleString('es', { dateStyle: 'medium', timeStyle: 'short' })
}

async function cargar(): Promise<void> {
  cargando.value = true
  error.value = null
  try {
    solicitud.value = await obtenerSolicitud(props.id)
  } catch (e) {
    error.value = mensajeDeError(e, 'No se pudo cargar la solicitud.')
  } finally {
    cargando.value = false
  }
}

function abrirModal(accion: Accion): void {
  errorModal.value = null
  accionActiva.value = accion
  if (accion === 'asignar' && agentes.value.length === 0) {
    listarAgentes()
      .then((lista) => {
        agentes.value = lista
      })
      .catch(() => {
        toast.mostrar('No se pudo cargar la lista de agentes.', 'error')
      })
  }
}

function cerrarModal(): void {
  accionActiva.value = null
  errorModal.value = null
}

async function confirmarAccion(payload: { agenteId?: string; motivo?: string }): Promise<void> {
  if (!accionActiva.value || !solicitud.value) return

  enviandoAccion.value = true
  errorModal.value = null
  try {
    solicitud.value = await ejecutarTransicion(solicitud.value.id, {
      accion: accionActiva.value,
      ...payload,
    })
    toast.mostrar('Acción aplicada correctamente.', 'exito')
    accionActiva.value = null
  } catch (e) {
    errorModal.value = mensajeDeError(e, 'No se pudo aplicar la acción.')
  } finally {
    enviandoAccion.value = false
  }
}

function irAEditar(): void {
  if (solicitud.value) {
    router.push({ name: 'solicitudes-editar', params: { id: solicitud.value.id } })
  }
}

onMounted(cargar)
</script>

<template>
  <div>
    <p v-if="cargando" class="text-sm text-slate-500">Cargando…</p>
    <p v-else-if="error" class="text-sm text-red-600">{{ error }}</p>

    <div v-else-if="solicitud" class="space-y-6">
      <div class="flex items-start justify-between gap-4 rounded-lg border border-slate-200 bg-white p-6">
        <div class="space-y-3">
          <div class="flex flex-wrap items-center gap-2">
            <span data-testid="detalle-codigo" class="font-mono text-sm text-slate-500">{{ solicitud.codigo }}</span>
            <span
              data-testid="detalle-estado"
              class="rounded-full bg-slate-100 px-2 py-0.5 text-xs font-medium text-slate-700"
            >
              {{ solicitud.estado }}
            </span>
            <span
              data-testid="detalle-prioridad"
              class="rounded-full bg-slate-100 px-2 py-0.5 text-xs font-medium text-slate-700"
            >
              {{ solicitud.prioridad }}
            </span>
            <span
              v-if="solicitud.vencida"
              data-testid="detalle-vencida"
              class="rounded-full bg-red-100 px-2 py-0.5 text-xs font-medium text-red-700"
            >
              Vencida
            </span>
          </div>
          <h1 data-testid="detalle-titulo" class="text-xl font-semibold text-slate-800">{{ solicitud.titulo }}</h1>
          <p data-testid="detalle-descripcion" class="whitespace-pre-line text-sm text-slate-600">
            {{ solicitud.descripcion }}
          </p>
        </div>

        <button
          v-if="puedeEditarSolicitud"
          data-testid="btn-editar"
          type="button"
          class="shrink-0 rounded-md border border-slate-300 px-3 py-1.5 text-sm text-slate-700 hover:bg-slate-100"
          @click="irAEditar"
        >
          Editar
        </button>
      </div>

      <div class="grid grid-cols-2 gap-4 rounded-lg border border-slate-200 bg-white p-6 text-sm sm:grid-cols-3">
        <div>
          <div class="text-xs uppercase text-slate-400">Categoría</div>
          <div data-testid="detalle-categoria">{{ solicitud.categoria.nombre }}</div>
        </div>
        <div>
          <div class="text-xs uppercase text-slate-400">Agente</div>
          <div data-testid="detalle-agente">{{ solicitud.agente?.nombre ?? 'Sin asignar' }}</div>
        </div>
        <div>
          <div class="text-xs uppercase text-slate-400">Creación</div>
          <div data-testid="detalle-fecha-creacion">{{ formatearFecha(solicitud.fechaCreacion) }}</div>
        </div>
        <div>
          <div class="text-xs uppercase text-slate-400">Límite SLA</div>
          <div data-testid="detalle-fecha-limite">{{ formatearFecha(solicitud.fechaLimiteSla) }}</div>
        </div>
        <div v-if="motivoMostrado" class="col-span-2 sm:col-span-3">
          <div class="text-xs uppercase text-slate-400">Motivo</div>
          <div data-testid="detalle-motivo">{{ motivoMostrado }}</div>
        </div>
      </div>

      <div v-if="accionesVisibles.length > 0" class="flex flex-wrap gap-3">
        <button
          v-for="accion in accionesVisibles"
          :key="accion"
          :data-testid="`btn-accion-${accion}`"
          type="button"
          class="rounded-md bg-slate-800 px-4 py-2 text-sm font-medium capitalize text-white hover:bg-slate-700"
          @click="abrirModal(accion)"
        >
          {{ accion }}
        </button>
      </div>
    </div>

    <AccionModal
      v-if="accionActiva"
      :accion="accionActiva"
      :agentes="agentes"
      :error-servidor="errorModal"
      :enviando="enviandoAccion"
      @confirmar="confirmarAccion"
      @cancelar="cerrarModal"
    />
  </div>
</template>
