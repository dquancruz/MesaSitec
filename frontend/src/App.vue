<script setup lang="ts">
import NavBar from '@/components/NavBar.vue'
import ToastMensaje from '@/components/ToastMensaje.vue'
</script>

<template>
  <div class="min-h-screen bg-slate-50 font-sans text-slate-800 antialiased">
    <NavBar />
    <main class="mx-auto max-w-6xl px-4 py-8 sm:px-6">
      <RouterView />
    </main>
    <ToastMensaje />
  </div>
</template>
