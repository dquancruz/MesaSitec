/**
 * Sección 6.1 del enunciado: forma obligatoria de toda respuesta de error. Se mantiene a mano porque
 * no existe un schema `ErrorRespuestaDto` en el OpenAPI generado: los controllers nunca declaran
 * `[ProducesResponseType(typeof(ErrorRespuestaDto), ...)]` para sus respuestas de error (las arma el
 * middleware de excepciones, no la firma de la acción), así que Swashbuckle no tiene cómo documentarlas.
 */
export interface ProblemaApi {
  type: string
  title: string
  status: number
  detail: string
  codigo: string
  errores?: Record<string, string[]>
}
