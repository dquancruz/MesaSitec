<script setup lang="ts">
import { useToastStore } from '@/stores/toast'

const toast = useToastStore()
</script>

<template>
  <Transition
    enter-active-class="transition duration-150 ease-out"
    enter-from-class="opacity-0 translate-y-1"
    enter-to-class="opacity-100 translate-y-0"
    leave-active-class="transition duration-150 ease-in"
    leave-from-class="opacity-100 translate-y-0"
    leave-to-class="opacity-0 translate-y-1"
  >
    <div
      v-if="toast.mensaje"
      data-testid="toast-mensaje"
      role="alert"
      class="fixed bottom-4 right-4 z-50 max-w-sm rounded-md px-4 py-3 text-sm font-medium text-white shadow-lg"
      :class="toast.tipo === 'error' ? 'bg-rose-600' : 'bg-emerald-600'"
    >
      {{ toast.mensaje }}
    </div>
  </Transition>
</template>
