<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { useSolicitudesStore } from '@/stores/solicitudes'
import { useCategoriasStore } from '@/stores/categorias'
import { useToastStore } from '@/stores/toast'
import type { Estado, Prioridad } from '@/types/dominio'

const router = useRouter()
const store = useSolicitudesStore()
const categoriasStore = useCategoriasStore()
const toast = useToastStore()

watch(
  () => store.error,
  (mensaje) => {
    if (mensaje) toast.mostrar(mensaje, 'error')
  },
)

const estados: Estado[] = ['Nueva', 'Asignada', 'EnProceso', 'Resuelta', 'Cerrada', 'Cancelada']
const prioridades: Prioridad[] = ['Baja', 'Media', 'Alta', 'Critica']

const busquedaInput = ref('')
let temporizadorBusqueda: ReturnType<typeof setTimeout> | null = null

watch(busquedaInput, (valor) => {
  if (temporizadorBusqueda) clearTimeout(temporizadorBusqueda)
  temporizadorBusqueda = setTimeout(() => {
    store.actualizarFiltro({ q: valor || undefined })
    store.cargar()
  }, 400)
})

function onCambiarEstado(evento: Event): void {
  const valor = (evento.target as HTMLSelectElement).value
  store.actualizarFiltro({ estado: (valor || undefined) as Estado | undefined })
  store.cargar()
}

function onCambiarPrioridad(evento: Event): void {
  const valor = (evento.target as HTMLSelectElement).value
  store.actualizarFiltro({ prioridad: (valor || undefined) as Prioridad | undefined })
  store.cargar()
}

function onCambiarCategoria(evento: Event): void {
  const valor = (evento.target as HTMLSelectElement).value
  store.actualizarFiltro({ categoriaId: valor || undefined })
  store.cargar()
}

function onCambiarVencidas(evento: Event): void {
  const marcado = (evento.target as HTMLInputElement).checked
  store.actualizarFiltro({ vencidas: marcado ? true : undefined })
  store.cargar()
}

function limpiarFiltros(): void {
  busquedaInput.value = ''
  store.limpiarFiltros()
  store.cargar()
}

function irAPagina(pagina: number): void {
  store.actualizarFiltro({ page: pagina })
  store.cargar()
}

function abrirDetalle(id: string): void {
  router.push({ name: 'solicitudes-detalle', params: { id } })
}

function formatearFecha(iso: string): string {
  return new Date(iso).toLocaleString('es', { dateStyle: 'medium', timeStyle: 'short' })
}

onMounted(() => {
  categoriasStore.asegurarCargadas()
  store.cargar()
})
</script>

<template>
  <div class="space-y-4">
    <div class="flex items-center justify-between">
      <h1 class="text-xl font-semibold text-slate-800">Solicitudes</h1>
      <RouterLink
        data-testid="btn-nueva-solicitud"
        :to="{ name: 'solicitudes-nueva' }"
        class="rounded-md bg-slate-800 px-4 py-2 text-sm font-medium text-white hover:bg-slate-700"
      >
        Nueva solicitud
      </RouterLink>
    </div>

    <div class="flex flex-wrap items-end gap-3 rounded-lg border border-slate-200 bg-white p-4">
      <div>
        <label class="mb-1 block text-xs font-medium text-slate-600" for="filtro-estado-input">Estado</label>
        <select
          id="filtro-estado-input"
          data-testid="filtro-estado"
          class="rounded-md border border-slate-300 px-2 py-1.5 text-sm"
          :value="store.filtro.estado ?? ''"
          @change="onCambiarEstado"
        >
          <option value="">Todos</option>
          <option v-for="e in estados" :key="e" :value="e">{{ e }}</option>
        </select>
      </div>

      <div>
        <label class="mb-1 block text-xs font-medium text-slate-600" for="filtro-prioridad-input">Prioridad</label>
        <select
          id="filtro-prioridad-input"
          data-testid="filtro-prioridad"
          class="rounded-md border border-slate-300 px-2 py-1.5 text-sm"
          :value="store.filtro.prioridad ?? ''"
          @change="onCambiarPrioridad"
        >
          <option value="">Todas</option>
          <option v-for="p in prioridades" :key="p" :value="p">{{ p }}</option>
        </select>
      </div>

      <div>
        <label class="mb-1 block text-xs font-medium text-slate-600" for="filtro-categoria-input">Categoría</label>
        <select
          id="filtro-categoria-input"
          data-testid="filtro-categoria"
          class="rounded-md border border-slate-300 px-2 py-1.5 text-sm"
          :value="store.filtro.categoriaId ?? ''"
          @change="onCambiarCategoria"
        >
          <option value="">Todas</option>
          <option v-for="c in categoriasStore.categorias" :key="c.id" :value="c.id">{{ c.nombre }}</option>
        </select>
      </div>

      <label class="flex items-center gap-2 pb-1.5 text-sm text-slate-700">
        <input
          data-testid="filtro-vencidas"
          type="checkbox"
          :checked="store.filtro.vencidas === true"
          @change="onCambiarVencidas"
        />
        Solo vencidas
      </label>

      <div class="flex-1 min-w-[200px]">
        <label class="mb-1 block text-xs font-medium text-slate-600" for="filtro-busqueda-input">Buscar</label>
        <input
          id="filtro-busqueda-input"
          v-model="busquedaInput"
          data-testid="filtro-busqueda"
          type="search"
          placeholder="Título, descripción o código…"
          class="w-full rounded-md border border-slate-300 px-2 py-1.5 text-sm"
        />
      </div>

      <button
        data-testid="btn-limpiar-filtros"
        type="button"
        class="rounded-md border border-slate-300 px-3 py-1.5 text-sm text-slate-700 hover:bg-slate-100"
        @click="limpiarFiltros"
      >
        Limpiar filtros
      </button>
    </div>

    <div v-if="store.cargando" data-testid="listado-cargando" class="rounded-lg border border-slate-200 bg-white p-8 text-center text-slate-500">
      Cargando solicitudes…
    </div>

    <div v-else-if="store.error" data-testid="listado-vacio" class="rounded-lg border border-red-200 bg-red-50 p-8 text-center text-red-700">
      {{ store.error }}
    </div>

    <div v-else-if="!store.resultado || store.resultado.items.length === 0" data-testid="listado-vacio" class="rounded-lg border border-slate-200 bg-white p-8 text-center text-slate-500">
      No hay solicitudes que coincidan con los filtros.
    </div>

    <div v-else class="overflow-x-auto rounded-lg border border-slate-200 bg-white">
      <table data-testid="tabla-solicitudes" class="w-full min-w-[720px] text-left text-sm">
        <thead class="border-b border-slate-200 bg-slate-50 text-slate-600">
          <tr>
            <th class="px-4 py-2 font-medium">Código</th>
            <th class="px-4 py-2 font-medium">Título</th>
            <th class="px-4 py-2 font-medium">Estado</th>
            <th class="px-4 py-2 font-medium">Prioridad</th>
            <th class="px-4 py-2 font-medium">Categoría</th>
            <th class="px-4 py-2 font-medium">SLA</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="item in store.resultado.items"
            :key="item.id"
            data-testid="fila-solicitud"
            :data-codigo="item.codigo"
            class="cursor-pointer border-b border-slate-100 last:border-0 hover:bg-slate-50"
            @click="abrirDetalle(item.id)"
          >
            <td data-testid="celda-codigo" class="px-4 py-2 font-mono text-xs">{{ item.codigo }}</td>
            <td class="px-4 py-2">{{ item.titulo }}</td>
            <td data-testid="celda-estado" class="px-4 py-2">{{ item.estado }}</td>
            <td data-testid="celda-prioridad" class="px-4 py-2">{{ item.prioridad }}</td>
            <td class="px-4 py-2">{{ item.categoria.nombre }}</td>
            <td data-testid="celda-sla" class="px-4 py-2">
              <div class="flex items-center gap-2">
                <span>{{ formatearFecha(item.fechaLimiteSla) }}</span>
                <span
                  v-if="item.vencida"
                  data-testid="badge-vencida"
                  class="rounded-full bg-red-100 px-2 py-0.5 text-xs font-medium text-red-700"
                >
                  Vencida
                </span>
              </div>
            </td>
          </tr>
        </tbody>
      </table>

      <div class="flex items-center justify-between border-t border-slate-200 px-4 py-3 text-sm">
        <button
          data-testid="paginacion-anterior"
          type="button"
          class="rounded-md border border-slate-300 px-3 py-1.5 disabled:opacity-40"
          :disabled="store.resultado.page <= 1"
          @click="irAPagina(store.resultado.page - 1)"
        >
          Anterior
        </button>
        <span data-testid="paginacion-info" class="text-slate-600">
          Página {{ store.resultado.page }} de {{ store.resultado.totalPaginas }} — {{ store.resultado.total }} resultados
        </span>
        <button
          data-testid="paginacion-siguiente"
          type="button"
          class="rounded-md border border-slate-300 px-3 py-1.5 disabled:opacity-40"
          :disabled="store.resultado.page >= store.resultado.totalPaginas"
          @click="irAPagina(store.resultado.page + 1)"
        >
          Siguiente
        </button>
      </div>
    </div>
  </div>
</template>
