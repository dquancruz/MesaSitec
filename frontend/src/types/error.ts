/** Sección 6.1 del enunciado: forma obligatoria de toda respuesta de error. */
export interface ProblemaApi {
  type: string
  title: string
  status: number
  detail: string
  codigo: string
  errores?: Record<string, string[]>
}
