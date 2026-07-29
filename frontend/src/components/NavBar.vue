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
  <nav data-testid="app-nav" class="flex items-center justify-between border-b border-slate-200 bg-white px-6 py-3">
    <RouterLink :to="{ name: 'solicitudes' }" class="text-lg font-semibold text-slate-800">MesaSitec</RouterLink>

    <div v-if="auth.usuario" class="flex items-center gap-4 text-sm">
      <div class="text-right">
        <div data-testid="nav-usuario-nombre" class="font-medium text-slate-800">{{ auth.usuario.nombre }}</div>
        <div data-testid="nav-usuario-rol" class="text-slate-500">
          {{ auth.usuario.rol }} · {{ auth.usuario.tenantNombre }}
        </div>
      </div>
      <button
        data-testid="btn-logout"
        type="button"
        class="rounded-md border border-slate-300 px-3 py-1.5 text-slate-700 hover:bg-slate-100"
        @click="logout"
      >
        Salir
      </button>
    </div>
  </nav>
</template>
