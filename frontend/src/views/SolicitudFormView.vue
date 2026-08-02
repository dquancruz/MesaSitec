<script setup lang="ts">
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useCategoriasStore } from '@/stores/categorias'
import { useToastStore } from '@/stores/toast'
import { crearSolicitud, editarSolicitud, obtenerSolicitud } from '@/api/solicitudes'
import { extraerProblema, mensajeDeError } from '@/api/errores'
import type { Prioridad } from '@/types/dominio'

const route = useRoute()
const router = useRouter()
const categoriasStore = useCategoriasStore()
const toast = useToastStore()

const id = computed(() => (typeof route.params.id === 'string' ? route.params.id : null))
const esEdicion = computed(() => id.value !== null)

const prioridades: Prioridad[] = ['Baja', 'Media', 'Alta', 'Critica']

const titulo = ref('')
const descripcion = ref('')
const categoriaId = ref('')
const prioridad = ref<Prioridad>('Media')

const errorTitulo = ref<string | null>(null)
const errorDescripcion = ref<string | null>(null)
const errorCategoria = ref<string | null>(null)
const enviando = ref(false)
const cargandoInicial = ref(false)

function limpiarErroresDeCampo(): void {
  errorTitulo.value = null
  errorDescripcion.value = null
  errorCategoria.value = null
}

function validarLocalmente(): boolean {
  limpiarErroresDeCampo()
  let valido = true

  if (titulo.value.trim().length < 5 || titulo.value.trim().length > 120) {
    errorTitulo.value = 'El título debe tener entre 5 y 120 caracteres.'
    valido = false
  }
  if (descripcion.value.trim().length < 10 || descripcion.value.trim().length > 4000) {
    errorDescripcion.value = 'La descripción debe tener entre 10 y 4000 caracteres.'
    valido = false
  }
  if (!categoriaId.value) {
    errorCategoria.value = 'Selecciona una categoría.'
    valido = false
  }

  return valido
}

function aplicarErroresDelServidor(error: unknown): void {
  const problema = extraerProblema(error)
  if (problema?.errores) {
    errorTitulo.value = problema.errores.titulo?.[0] ?? null
    errorDescripcion.value = problema.errores.descripcion?.[0] ?? null
    errorCategoria.value = problema.errores.categoriaId?.[0] ?? null
  }
  toast.mostrar(mensajeDeError(error, 'No se pudo guardar la solicitud.'), 'error')
}

async function enviar(): Promise<void> {
  if (!validarLocalmente()) return

  enviando.value = true
  try {
    const payload = {
      titulo: titulo.value.trim(),
      descripcion: descripcion.value.trim(),
      categoriaId: categoriaId.value,
      prioridad: prioridad.value,
    }

    const solicitud = esEdicion.value && id.value
      ? await editarSolicitud(id.value, payload)
      : await crearSolicitud(payload)

    toast.mostrar(esEdicion.value ? 'Solicitud actualizada.' : 'Solicitud creada.', 'exito')
    await router.push({ name: 'solicitudes-detalle', params: { id: solicitud.id } })
  } catch (error) {
    aplicarErroresDelServidor(error)
  } finally {
    enviando.value = false
  }
}

function cancelar(): void {
  if (esEdicion.value && id.value) {
    router.push({ name: 'solicitudes-detalle', params: { id: id.value } })
  } else {
    router.push({ name: 'solicitudes' })
  }
}

onMounted(async () => {
  await categoriasStore.asegurarCargadas()

  if (esEdicion.value && id.value) {
    cargandoInicial.value = true
    try {
      const solicitud = await obtenerSolicitud(id.value)
      titulo.value = solicitud.titulo
      descripcion.value = solicitud.descripcion
      categoriaId.value = solicitud.categoria.id
      prioridad.value = solicitud.prioridad
    } catch (error) {
      toast.mostrar(mensajeDeError(error, 'No se pudo cargar la solicitud.'), 'error')
    } finally {
      cargandoInicial.value = false
    }
  }
})
</script>

<template>
  <div class="mx-auto max-w-xl rounded-lg border border-slate-200 bg-white p-6 shadow-sm sm:p-8">
    <h1 class="mb-6 text-xl font-bold tracking-tight text-slate-900">
      {{ esEdicion ? 'Editar solicitud' : 'Nueva solicitud' }}
    </h1>

    <p v-if="cargandoInicial" class="text-sm text-slate-500">Cargando…</p>

    <form v-else class="space-y-5" @submit.prevent="enviar">
      <div>
        <label class="mb-1 block text-sm font-medium text-slate-700" for="form-titulo-input">Título</label>
        <input
          id="form-titulo-input"
          v-model="titulo"
          data-testid="form-titulo"
          type="text"
          class="w-full rounded-md border border-slate-300 px-3 py-2 text-sm transition-colors focus:border-accent-500 focus:outline-none focus:ring-1 focus:ring-accent-500"
        />
        <p v-if="errorTitulo" data-testid="error-titulo" class="mt-1 text-sm text-rose-600">{{ errorTitulo }}</p>
      </div>

      <div>
        <label class="mb-1 block text-sm font-medium text-slate-700" for="form-descripcion-input">Descripción</label>
        <textarea
          id="form-descripcion-input"
          v-model="descripcion"
          data-testid="form-descripcion"
          rows="4"
          class="w-full rounded-md border border-slate-300 px-3 py-2 text-sm transition-colors focus:border-accent-500 focus:outline-none focus:ring-1 focus:ring-accent-500"
        ></textarea>
        <p v-if="errorDescripcion" data-testid="error-descripcion" class="mt-1 text-sm text-rose-600">
          {{ errorDescripcion }}
        </p>
      </div>

      <div>
        <label class="mb-1 block text-sm font-medium text-slate-700" for="form-categoria-input">Categoría</label>
        <select
          id="form-categoria-input"
          v-model="categoriaId"
          data-testid="form-categoria"
          class="w-full rounded-md border border-slate-300 px-3 py-2 text-sm transition-colors focus:border-accent-500 focus:outline-none focus:ring-1 focus:ring-accent-500"
        >
          <option value="" disabled>Selecciona una categoría</option>
          <option v-for="c in categoriasStore.categorias" :key="c.id" :value="c.id">{{ c.nombre }}</option>
        </select>
        <p v-if="errorCategoria" data-testid="error-categoria" class="mt-1 text-sm text-rose-600">
          {{ errorCategoria }}
        </p>
      </div>

      <div>
        <label class="mb-1 block text-sm font-medium text-slate-700" for="form-prioridad-input">Prioridad</label>
        <select
          id="form-prioridad-input"
          v-model="prioridad"
          data-testid="form-prioridad"
          class="w-full rounded-md border border-slate-300 px-3 py-2 text-sm transition-colors focus:border-accent-500 focus:outline-none focus:ring-1 focus:ring-accent-500"
        >
          <option v-for="p in prioridades" :key="p" :value="p">{{ p }}</option>
        </select>
      </div>

      <div class="flex gap-3 pt-2">
        <button
          data-testid="form-submit"
          type="submit"
          :disabled="enviando"
          class="rounded-md bg-accent-600 px-4 py-2 text-sm font-semibold text-white shadow-sm transition-colors hover:bg-accent-700 disabled:opacity-50 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-500 focus-visible:ring-offset-2"
        >
          {{ esEdicion ? 'Guardar cambios' : 'Crear solicitud' }}
        </button>
        <button
          data-testid="form-cancelar"
          type="button"
          class="rounded-md border border-slate-300 px-4 py-2 text-sm font-medium text-slate-600 transition-colors hover:border-slate-400 hover:bg-slate-50 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-500 focus-visible:ring-offset-2"
          @click="cancelar"
        >
          Cancelar
        </button>
      </div>
    </form>
  </div>
</template>
