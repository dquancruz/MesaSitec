import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Categoria } from '@/types/categoria'
import { listarCategorias } from '@/api/categorias'

export const useCategoriasStore = defineStore('categorias', () => {
  const categorias = ref<Categoria[]>([])
  const cargado = ref(false)

  async function asegurarCargadas(): Promise<void> {
    if (cargado.value) return
    categorias.value = await listarCategorias()
    cargado.value = true
  }

  return { categorias, cargado, asegurarCargadas }
})
