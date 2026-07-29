import type { Accion, Estado, Rol } from '@/types/dominio'

/**
 * Reimplementación en TS de RN-02 (máquina de estados) + RN-03 (permisos por rol), solo para decidir
 * qué botones renderizar. La aplicación real de las reglas ocurre siempre en el backend; esto es
 * exclusivamente para que los botones no permitidos ni siquiera existan en el DOM (sección 7.5).
 */
const TRANSICIONES: Record<Estado, Accion[]> = {
  Nueva: ['asignar', 'cancelar'],
  Asignada: ['iniciar', 'asignar', 'cancelar'],
  EnProceso: ['resolver', 'asignar', 'cancelar'],
  Resuelta: ['cerrar', 'reabrir'],
  Cerrada: [],
  Cancelada: [],
}

function puedeEjecutarAccionPorRol(rol: Rol, accion: Accion, esPropia: boolean): boolean {
  switch (accion) {
    case 'asignar':
    case 'iniciar':
    case 'resolver':
    case 'reabrir':
      return rol === 'Admin' || rol === 'Agente'
    case 'cerrar':
      return rol === 'Admin' || rol === 'Agente' || (rol === 'Solicitante' && esPropia)
    case 'cancelar':
      return rol === 'Admin'
  }
}

export function accionesDisponibles(estado: Estado, rol: Rol, esPropia: boolean): Accion[] {
  return TRANSICIONES[estado].filter((accion) => puedeEjecutarAccionPorRol(rol, accion, esPropia))
}

export function puedeEditar(rol: Rol, esPropia: boolean, estado: Estado): boolean {
  if (rol === 'Admin' || rol === 'Agente') return true
  return rol === 'Solicitante' && esPropia && estado === 'Nueva'
}
