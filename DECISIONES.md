# Decisiones

## 1. Tres decisiones técnicas

**a) `IAppDbContext` (interfaz con `DbSet<T>`) en vez de un repositorio por entidad.**
Aplicacion depende de una interfaz mínima con los `DbSet` necesarios y `SaveChangesAsync`, en vez de `IUsuarioRepository`, `ISolicitudRepository`, etc. Un repositorio por entidad hubiera añadido una capa de indirección que, para el alcance de esta prueba, no compra nada: la lógica que de verdad hay que probar sin levantar la app (máquina de estados, SLA, permisos) ya vive en `Dominio`, sin ningún acceso a datos. `IAppDbContext` es más rápido de escribir y sigue permitiendo reemplazar la implementación en tests si hiciera falta.

**b) Aislamiento de tenant (RN-01) vía `HasQueryFilter` global de EF Core, no un `.Where()` manual en cada consulta.**
El filtro se define una sola vez en `OnModelCreating` y se aplica automáticamente a *toda* consulta sobre `Usuario`, `Categoria` y `Solicitud`, resuelto desde `ICurrentUsuario` (los claims del JWT). La alternativa —agregar `.Where(x => x.TenantId == tenantActual)` a mano en cada método de cada servicio— es exactamente el escenario que el enunciado marca como el más riesgoso ("un filtro olvidado en una consulta"). Con el filtro global, ese olvido deja de ser posible: un desarrollador nuevo que agregue un endpoint no tiene que *acordarse* de nada.

**c) `Prioridad` se guarda como el int nativo del enum, no como string.**
Al principio configuré `Prioridad` con `HasConversion<string>()` (igual que `Estado`, por consistencia). Al probar el endpoint `GET /solicitudes?sort=-prioridad` a mano, noté que el orden salía alfabético (Alta, Baja, Critica, Media) en vez de por severidad. La razón: SQLite ordena por el valor de la columna, y si la columna es texto, ordena el texto. Revertí esa conversión solo para `Prioridad`: como el enum se declaró en orden de severidad (`Baja=0 < Media=1 < Alta=2 < Critica=3`), el int nativo ordena correctamente sin lógica adicional. Quedó cubierto por un test.

## 2. Uso de IA

Usé Claude Code (agéntico) para generar la totalidad del código de las cuatro capas del backend, la suite de xUnit y el frontend completo, a partir de una arquitectura y un orden de trabajo que definí y aprobé explícitamente antes de que se escribiera una sola línea (equivalente al plan de la sección 9 del enunciado, pero más granular). Verifiqué manualmente el comportamiento —no solo confié en que "compiló"—: probé por API (curl) el aislamiento de tenant, la máquina de estados completa, RN-05/RN-06, y luego en un navegador real todo el flujo de UI (login, filtros, paginación, creación con validación, asignación con selector de agentes, edición, y la ausencia real en el DOM de los botones no permitidos). Encontré y corrí a arreglar dos bugs reales de esa manera (ver más abajo y el `CHANGELOG.md`), lo cual me obligó a entender el código generado, no solo a aceptarlo.

## 3. Qué haría distinto con una semana más

Agregaría pruebas automatizadas de frontend (component tests con Vitest + Vue Testing Library, o un e2e básico con Playwright) en vez de depender solo de verificación manual en navegador. También generaría los tipos TypeScript del DTO desde el `swagger.json` (con `openapi-typescript`) para eliminar el riesgo de que un tipo escrito a mano se desincronice del contrato real, e incluiría `docker-compose.yml` para bajar el "levantar el proyecto" a un solo comando.

## 4. Dónde me atasqué

Al construir el modal de "asignar" en el detalle de una solicitud, me di cuenta de que el contrato de 9 endpoints no incluye ninguna forma de listar los agentes de una organización — sin eso, el selector de agente de la UI no tiene de dónde sacar las opciones. Evalué inventar un input de texto para pegar un GUID a mano (mala UX, pero literal al contrato) contra agregar un endpoint mínimo fuera del contrato. Elegí agregar `GET /api/v1/usuarios/agentes`, porque sin él la acción "asignar" —parte central de RN-05— sería inutilizable desde la interfaz. Lo dejé explícito en el README, en el CHANGELOG y en el propio controller, en vez de agregarlo en silencio.
