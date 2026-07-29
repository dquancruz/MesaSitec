<script setup lang="ts">
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { mensajeDeError } from '@/api/errores'

const email = ref('')
const password = ref('')
const cargando = ref(false)
const error = ref<string | null>(null)

const auth = useAuthStore()
const router = useRouter()
const route = useRoute()

async function enviar(): Promise<void> {
  error.value = null
  cargando.value = true
  try {
    await auth.iniciarSesion(email.value, password.value)
    const redirect = typeof route.query.redirect === 'string' ? route.query.redirect : '/solicitudes'
    await router.push(redirect)
  } catch (e) {
    error.value = mensajeDeError(e, 'No se pudo iniciar sesión. Verifica tus credenciales.')
  } finally {
    cargando.value = false
  }
}
</script>

<template>
  <div class="mx-auto mt-16 max-w-sm rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
    <h1 class="mb-4 text-xl font-semibold text-slate-800">Iniciar sesión</h1>
    <form class="space-y-4" @submit.prevent="enviar">
      <div>
        <label class="mb-1 block text-sm font-medium text-slate-700" for="login-email-input">Email</label>
        <input
          id="login-email-input"
          v-model="email"
          data-testid="login-email"
          type="email"
          autocomplete="username"
          required
          class="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:border-slate-500 focus:outline-none"
        />
      </div>
      <div>
        <label class="mb-1 block text-sm font-medium text-slate-700" for="login-password-input">Contraseña</label>
        <input
          id="login-password-input"
          v-model="password"
          data-testid="login-password"
          type="password"
          autocomplete="current-password"
          required
          class="w-full rounded-md border border-slate-300 px-3 py-2 text-sm focus:border-slate-500 focus:outline-none"
        />
      </div>
      <p v-if="error" data-testid="login-error" class="text-sm text-red-600">{{ error }}</p>
      <button
        data-testid="login-submit"
        type="submit"
        :disabled="cargando"
        class="w-full rounded-md bg-slate-800 px-4 py-2 text-sm font-medium text-white hover:bg-slate-700 disabled:opacity-50"
      >
        {{ cargando ? 'Ingresando…' : 'Ingresar' }}
      </button>
    </form>
  </div>
</template>
