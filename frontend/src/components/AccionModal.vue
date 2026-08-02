<script setup lang="ts">
import { ref, watch } from 'vue'
import type { Accion } from '@/types/dominio'
import type { AgenteResumen } from '@/types/usuario'

const props = defineProps<{
  accion: Accion
  agentes: AgenteResumen[]
  errorServidor: string | null
  enviando: boolean
}>()

const emit = defineEmits<{
  confirmar: [payload: { agenteId?: string; motivo?: string }]
  cancelar: []
}>()

const MINIMO_MOTIVO: Partial<Record<Accion, number>> = { resolver: 20, cancelar: 10 }

const agenteId = ref('')
const motivo = ref('')
const errorLocal = ref<string | null>(null)

function validar(): boolean {
  errorLocal.value = null

  if (props.accion === 'asignar' && !agenteId.value) {
    errorLocal.value = 'Selecciona un agente.'
    return false
  }

  const minimo = MINIMO_MOTIVO[props.accion]
  if (minimo !== undefined && motivo.value.trim().length < minimo) {
    errorLocal.value = `El motivo debe tener al menos ${minimo} caracteres.`
    return false
  }

  return true
}

function confirmar(): void {
  if (!validar()) return
  emit('confirmar', {
    agenteId: props.accion === 'asignar' ? agenteId.value : undefined,
    motivo: motivo.value.trim() || undefined,
  })
}

watch(
  () => props.accion,
  () => {
    agenteId.value = ''
    motivo.value = ''
    errorLocal.value = null
  },
)
</script>

<template>
  <div class="fixed inset-0 z-40 flex items-center justify-center bg-slate-900/40 p-4 backdrop-blur-[2px]">
    <div data-testid="modal-accion" class="w-full max-w-md rounded-lg bg-white p-6 shadow-xl">
      <h2 class="mb-4 text-lg font-bold capitalize tracking-tight text-slate-900">{{ accion }}</h2>

      <div v-if="accion === 'asignar'" class="mb-4">
        <label class="mb-1 block text-sm font-medium text-slate-700" for="modal-select-agente-input">Agente</label>
        <select
          id="modal-select-agente-input"
          v-model="agenteId"
          data-testid="modal-select-agente"
          class="w-full rounded-md border border-slate-300 px-3 py-2 text-sm transition-colors focus:border-accent-500 focus:outline-none focus:ring-1 focus:ring-accent-500"
        >
          <option value="" disabled>Selecciona un agente</option>
          <option v-for="a in agentes" :key="a.id" :value="a.id">{{ a.nombre }} ({{ a.email }})</option>
        </select>
      </div>

      <div v-if="accion === 'resolver' || accion === 'cancelar'" class="mb-4">
        <label class="mb-1 block text-sm font-medium text-slate-700" for="modal-motivo-input">Motivo</label>
        <textarea
          id="modal-motivo-input"
          v-model="motivo"
          data-testid="modal-motivo"
          rows="3"
          class="w-full rounded-md border border-slate-300 px-3 py-2 text-sm transition-colors focus:border-accent-500 focus:outline-none focus:ring-1 focus:ring-accent-500"
        ></textarea>
      </div>

      <p v-if="errorLocal ?? errorServidor" data-testid="modal-error" class="mb-4 text-sm text-rose-600">
        {{ errorLocal ?? errorServidor }}
      </p>

      <div class="flex justify-end gap-3">
        <button
          data-testid="modal-cancelar"
          type="button"
          class="rounded-md border border-slate-300 px-4 py-2 text-sm font-medium text-slate-600 transition-colors hover:border-slate-400 hover:bg-slate-50 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-500 focus-visible:ring-offset-2"
          @click="emit('cancelar')"
        >
          Cancelar
        </button>
        <button
          data-testid="modal-confirmar"
          type="button"
          :disabled="enviando"
          class="rounded-md bg-accent-600 px-4 py-2 text-sm font-semibold text-white shadow-sm transition-colors hover:bg-accent-700 disabled:opacity-50 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-500 focus-visible:ring-offset-2"
          @click="confirmar"
        >
          Confirmar
        </button>
      </div>
    </div>
  </div>
</template>
