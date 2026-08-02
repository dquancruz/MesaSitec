<script setup lang="ts">
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const auth = useAuthStore()
const router = useRouter()

async function logout(): Promise<void> {
  auth.cerrarSesion()
  await router.push({ name: 'login' })
}
</script>

<template>
  <nav
    data-testid="app-nav"
    class="sticky top-0 z-30 flex items-center justify-between border-b border-slate-200 bg-white/90 px-6 py-3 backdrop-blur-sm"
  >
    <RouterLink
      :to="{ name: 'solicitudes' }"
      class="flex items-center gap-2 text-lg font-extrabold tracking-tight text-slate-900 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-500 focus-visible:ring-offset-2 rounded-sm"
    >
      <span class="inline-block h-2 w-2 rounded-full bg-accent-600" aria-hidden="true" />
      MesaSitec
    </RouterLink>

    <div v-if="auth.usuario" class="flex items-center gap-4 text-sm">
      <div class="text-right leading-tight">
        <div data-testid="nav-usuario-nombre" class="font-semibold text-slate-800">{{ auth.usuario.nombre }}</div>
        <div data-testid="nav-usuario-rol" class="text-xs text-slate-500">
          {{ auth.usuario.rol }} · {{ auth.usuario.tenantNombre }}
        </div>
      </div>
      <button
        data-testid="btn-logout"
        type="button"
        class="rounded-md border border-slate-300 px-3 py-1.5 font-medium text-slate-700 transition-colors hover:border-slate-400 hover:bg-slate-50 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-accent-500 focus-visible:ring-offset-2"
        @click="logout"
      >
        Salir
      </button>
    </div>
  </nav>
</template>
