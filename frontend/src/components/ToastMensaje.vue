<script setup lang="ts">
import { useToastStore } from '@/stores/toast'

const toast = useToastStore()
</script>

<template>
  <div
    v-if="toast.mensaje"
    data-testid="toast-mensaje"
    role="alert"
    class="fixed bottom-4 right-4 z-50 max-w-sm rounded-md px-4 py-3 text-sm text-white shadow-lg"
    :class="toast.tipo === 'error' ? 'bg-red-600' : 'bg-emerald-600'"
  >
    {{ toast.mensaje }}
  </div>
</template>
