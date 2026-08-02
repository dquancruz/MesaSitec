<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { useRouter } from 'vue-router'
import { useSolicitudesStore } from '@/stores/solicitudes'
import { useCategoriasStore } from '@/stores/categorias'
import { useToastStore } from '@/stores/toast'
import type { Estado, Prioridad } from '@/types/dominio'
import { claseBadgeEstado, claseBadgePrioridad } from '@/utils/estilos'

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
  <div class="space-y-5">
    <div class="flex items-center justify-between">
      <div>
        <h1 class="text-2xl font-extrabold tracking-tight text-slate-900">Solicitudes</h1>
        <p v-if="store.resultado" class="mt-0.5 text-sm text-slate-500">
          {{ store.resultado.total }} en total
        </p>
      </div>
      <RouterLink
        data-testid="btn-nueva-solicitud"
        :to="{ name: 'solicitudes-nueva' }"
        class="rounded-md bg-accent-600 px-4 py-2 text-sm font-semibold text-white shadow-sm transition-colors hover:bg-accent-700 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-500 focus-visible:ring-offset-2"
      >
        Nueva solicitud
      </RouterLink>
    </div>

    <div class="flex flex-wrap items-end gap-4 rounded-lg border border-slate-200 bg-white p-4 shadow-sm">
      <div>
        <label class="mb-1 block text-xs font-medium text-slate-500" for="filtro-estado-input">Estado</label>
        <select
          id="filtro-estado-input"
          data-testid="filtro-estado"
          class="rounded-md border border-slate-300 px-2 py-1.5 text-sm text-slate-700 transition-colors focus:border-accent-500 focus:outline-none focus:ring-1 focus:ring-accent-500"
          :value="store.filtro.estado ?? ''"
          @change="onCambiarEstado"
        >
          <option value="">Todos</option>
          <option v-for="e in estados" :key="e" :value="e">{{ e }}</option>
        </select>
      </div>

      <div>
        <label class="mb-1 block text-xs font-medium text-slate-500" for="filtro-prioridad-input">Prioridad</label>
        <select
          id="filtro-prioridad-input"
          data-testid="filtro-prioridad"
          class="rounded-md border border-slate-300 px-2 py-1.5 text-sm text-slate-700 transition-colors focus:border-accent-500 focus:outline-none focus:ring-1 focus:ring-accent-500"
          :value="store.filtro.prioridad ?? ''"
          @change="onCambiarPrioridad"
        >
          <option value="">Todas</option>
          <option v-for="p in prioridades" :key="p" :value="p">{{ p }}</option>
        </select>
      </div>

      <div>
        <label class="mb-1 block text-xs font-medium text-slate-500" for="filtro-categoria-input">Categoría</label>
        <select
          id="filtro-categoria-input"
          data-testid="filtro-categoria"
          class="rounded-md border border-slate-300 px-2 py-1.5 text-sm text-slate-700 transition-colors focus:border-accent-500 focus:outline-none focus:ring-1 focus:ring-accent-500"
          :value="store.filtro.categoriaId ?? ''"
          @change="onCambiarCategoria"
        >
          <option value="">Todas</option>
          <option v-for="c in categoriasStore.categorias" :key="c.id" :value="c.id">{{ c.nombre }}</option>
        </select>
      </div>

      <label class="flex cursor-pointer items-center gap-2 pb-1.5 text-sm font-medium text-slate-700">
        <input
          data-testid="filtro-vencidas"
          type="checkbox"
          class="h-4 w-4 rounded border-slate-300 accent-accent-600 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-500 focus-visible:ring-offset-1"
          :checked="store.filtro.vencidas === true"
          @change="onCambiarVencidas"
        />
        Solo vencidas
      </label>

      <div class="min-w-[200px] flex-1">
        <label class="mb-1 block text-xs font-medium text-slate-500" for="filtro-busqueda-input">Buscar</label>
        <input
          id="filtro-busqueda-input"
          v-model="busquedaInput"
          data-testid="filtro-busqueda"
          type="search"
          placeholder="Título, descripción o código…"
          class="w-full rounded-md border border-slate-300 px-2 py-1.5 text-sm text-slate-700 transition-colors focus:border-accent-500 focus:outline-none focus:ring-1 focus:ring-accent-500"
        />
      </div>

      <button
        data-testid="btn-limpiar-filtros"
        type="button"
        class="rounded-md border border-slate-300 px-3 py-1.5 text-sm font-medium text-slate-600 transition-colors hover:border-slate-400 hover:bg-slate-50 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-500 focus-visible:ring-offset-2"
        @click="limpiarFiltros"
      >
        Limpiar filtros
      </button>
    </div>

    <div
      v-if="store.cargando"
      data-testid="listado-cargando"
      class="rounded-lg border border-slate-200 bg-white p-10 text-center text-sm text-slate-500"
    >
      Cargando solicitudes…
    </div>

    <div
      v-else-if="store.error"
      data-testid="listado-vacio"
      class="rounded-lg border border-rose-200 bg-rose-50 p-10 text-center text-sm text-rose-700"
    >
      {{ store.error }}
    </div>

    <div
      v-else-if="!store.resultado || store.resultado.items.length === 0"
      data-testid="listado-vacio"
      class="rounded-lg border border-dashed border-slate-300 bg-white p-10 text-center text-sm text-slate-500"
    >
      No hay solicitudes que coincidan con los filtros.
    </div>

    <div v-else class="overflow-hidden rounded-lg border border-slate-200 bg-white shadow-sm">
      <div class="overflow-x-auto">
        <table data-testid="tabla-solicitudes" class="w-full min-w-[720px] text-left text-sm">
          <thead class="border-b border-slate-200 bg-slate-50 text-xs font-semibold uppercase tracking-wide text-slate-500">
            <tr>
              <th class="px-4 py-3 font-semibold">Código</th>
              <th class="px-4 py-3 font-semibold">Título</th>
              <th class="px-4 py-3 font-semibold">Estado</th>
              <th class="px-4 py-3 font-semibold">Prioridad</th>
              <th class="px-4 py-3 font-semibold">Categoría</th>
              <th class="px-4 py-3 font-semibold">SLA</th>
            </tr>
          </thead>
          <tbody class="divide-y divide-slate-100">
            <tr
              v-for="item in store.resultado.items"
              :key="item.id"
              data-testid="fila-solicitud"
              :data-codigo="item.codigo"
              tabindex="0"
              class="cursor-pointer transition-colors hover:bg-accent-50/60 focus-visible:bg-accent-50/60 focus-visible:outline-none"
              @click="abrirDetalle(item.id)"
              @keydown.enter="abrirDetalle(item.id)"
            >
              <td data-testid="celda-codigo" class="px-4 py-3 font-mono text-xs text-slate-500">{{ item.codigo }}</td>
              <td class="px-4 py-3 font-medium text-slate-800">{{ item.titulo }}</td>
              <td data-testid="celda-estado" class="px-4 py-3">
                <span class="inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ring-1 ring-inset" :class="claseBadgeEstado(item.estado)">
                  {{ item.estado }}
                </span>
              </td>
              <td data-testid="celda-prioridad" class="px-4 py-3">
                <span class="inline-flex items-center rounded-full px-2 py-0.5 text-xs font-medium ring-1 ring-inset" :class="claseBadgePrioridad(item.prioridad)">
                  {{ item.prioridad }}
                </span>
              </td>
              <td class="px-4 py-3 text-slate-600">{{ item.categoria.nombre }}</td>
              <td data-testid="celda-sla" class="px-4 py-3">
                <div class="flex items-center gap-2">
                  <span class="text-slate-600">{{ formatearFecha(item.fechaLimiteSla) }}</span>
                  <span
                    v-if="item.vencida"
                    data-testid="badge-vencida"
                    class="inline-flex items-center rounded-full bg-rose-50 px-2 py-0.5 text-xs font-medium text-rose-700 ring-1 ring-inset ring-rose-600/20"
                  >
                    Vencida
                  </span>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div class="flex items-center justify-between border-t border-slate-200 bg-slate-50/60 px-4 py-3 text-sm">
        <button
          data-testid="paginacion-anterior"
          type="button"
          class="rounded-md border border-slate-300 bg-white px-3 py-1.5 font-medium text-slate-600 transition-colors hover:border-slate-400 hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-40 disabled:hover:bg-white"
          :disabled="store.resultado.page <= 1"
          @click="irAPagina(store.resultado.page - 1)"
        >
          Anterior
        </button>
        <span data-testid="paginacion-info" class="text-slate-500">
          Página {{ store.resultado.page }} de {{ store.resultado.totalPaginas }} — {{ store.resultado.total }} resultados
        </span>
        <button
          data-testid="paginacion-siguiente"
          type="button"
          class="rounded-md border border-slate-300 bg-white px-3 py-1.5 font-medium text-slate-600 transition-colors hover:border-slate-400 hover:bg-slate-50 disabled:cursor-not-allowed disabled:opacity-40 disabled:hover:bg-white"
          :disabled="store.resultado.page >= store.resultado.totalPaginas"
          @click="irAPagina(store.resultado.page + 1)"
        >
          Siguiente
        </button>
      </div>
    </div>
  </div>
</template>
