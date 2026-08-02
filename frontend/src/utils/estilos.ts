import type { Estado, Prioridad } from '@/types/dominio'

/**
 * Color semántico por valor: antes todas las badges de estado/prioridad usaban el mismo gris,
 * así que no se podía distinguir a simple vista una solicitud crítica de una baja, o "Nueva" de
 * "Cerrada". El color aquí es información, no decoración — reduce la carga cognitiva al escanear
 * la tabla de solicitudes.
 */
const CLASE_BADGE_ESTADO: Record<Estado, string> = {
  Nueva: 'bg-blue-50 text-blue-700 ring-blue-600/20',
  Asignada: 'bg-accent-50 text-accent-700 ring-accent-600/20',
  EnProceso: 'bg-amber-50 text-amber-700 ring-amber-600/20',
  Resuelta: 'bg-emerald-50 text-emerald-700 ring-emerald-600/20',
  Cerrada: 'bg-slate-100 text-slate-600 ring-slate-500/20',
  Cancelada: 'bg-rose-50 text-rose-700 ring-rose-600/20',
}

const CLASE_BADGE_PRIORIDAD: Record<Prioridad, string> = {
  Baja: 'bg-slate-100 text-slate-600 ring-slate-500/20',
  Media: 'bg-blue-50 text-blue-700 ring-blue-600/20',
  Alta: 'bg-amber-50 text-amber-700 ring-amber-600/20',
  Critica: 'bg-rose-50 text-rose-700 ring-rose-600/20',
}

export function claseBadgeEstado(estado: Estado): string {
  return CLASE_BADGE_ESTADO[estado]
}

export function claseBadgePrioridad(prioridad: Prioridad): string {
  return CLASE_BADGE_PRIORIDAD[prioridad]
}
