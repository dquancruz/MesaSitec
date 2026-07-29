import axios from 'axios'
import type { ProblemaApi } from '@/types/error'

/** Extrae el cuerpo application/problem+json de un error de Axios, si existe. */
export function extraerProblema(error: unknown): ProblemaApi | null {
  if (axios.isAxiosError(error) && error.response?.data) {
    return error.response.data as ProblemaApi
  }
  return null
}

export function mensajeDeError(error: unknown, mensajePorDefecto: string): string {
  return extraerProblema(error)?.detail ?? mensajePorDefecto
}
