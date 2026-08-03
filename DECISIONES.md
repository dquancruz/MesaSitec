# Decisiones

## 1. Tres decisiones técnicas

**a) `IAppDbContext` (interfaz con `DbSet<T>`) en vez de un repositorio por entidad.**
Aplicacion depende de una interfaz mínima con los `DbSet` necesarios y `SaveChangesAsync`, en vez de `IUsuarioRepository`, `ISolicitudRepository`, etc. Un repositorio por entidad hubiera añadido una capa de indirección que, para el alcance de esta prueba, no compra nada: la lógica que de verdad hay que probar sin levantar la app (máquina de estados, SLA, permisos) ya vive en `Dominio`, sin ningún acceso a datos. `IAppDbContext` es más rápido de escribir y sigue permitiendo reemplazar la implementación en tests si hiciera falta.

**b) Aislamiento de tenant (RN-01) vía `HasQueryFilter` global de EF Core, no un `.Where()` manual en cada consulta.**
El filtro se define una sola vez en `OnModelCreating` y se aplica automáticamente a *toda* consulta sobre `Usuario`, `Categoria` y `Solicitud`, resuelto desde `ICurrentUsuario` (los claims del JWT). La alternativa —agregar `.Where(x => x.TenantId == tenantActual)` a mano en cada método de cada servicio— es exactamente el escenario que el enunciado marca como el más riesgoso ("un filtro olvidado en una consulta"). Con el filtro global, ese olvido deja de ser posible: un desarrollador nuevo que agregue un endpoint no tiene que *acordarse* de nada.

**c) `Prioridad` se guarda como el int nativo del enum, no como string.**
Al principio configuré `Prioridad` con `HasConversion<string>()` (igual que `Estado`, por consistencia). Al probar el endpoint `GET /solicitudes?sort=-prioridad` a mano, noté que el orden salía alfabético (Alta, Baja, Critica, Media) en vez de por severidad. La razón: SQLite ordena por el valor de la columna, y si la columna es texto, ordena el texto. Revertí esa conversión solo para `Prioridad`: como el enum se declaró en orden de severidad (`Baja=0 < Media=1 < Alta=2 < Critica=3`), el int nativo ordena correctamente sin lógica adicional. Quedó cubierto por un test.

## 2. Uso de IA

Usé Claude Code de dos formas distintas: como copiloto de arquitectura y como generador del frontend completo; el **backend lo escribí yo**, apoyándome en IA para tareas repetitivas y para destrabarme en puntos concretos.

- **Arquitectura:** definí junto con Claude la separación en capas (Api/Aplicacion/Dominio/Infraestructura) y el enfoque para RN-01 (filtro global de EF Core) antes de escribir código — equivalente al plan de la sección 9 del enunciado, pero más granular.
- **Frontend:** generado en su mayor parte por Claude Code (vistas, router, store Pinia, cliente HTTP único, y todo el cableado de los `data-testid` de la sección 7.4), a partir de una especificación que revisé y aprobé.
- **Backend:** lo escribí yo — la máquina de estados (RN-02), la calculadora de SLA (RN-04), las políticas de permisos por rol (RN-03) y de motivo mínimo (RN-06), la validación de RN-05 y el manejo de errores por `codigo`. Usé IA para tareas repetitivas (scaffolding de DTOs, migraciones de EF Core, parte de la suite de xUnit) y para resolver dudas puntuales de sintaxis (p. ej. la forma exacta de declarar `HasQueryFilter`).
- **Depuración:** no me quedé con que "compiló". Probé por API (curl) el aislamiento de tenant, la máquina de estados completa y RN-05/RN-06, y en un navegador real todo el flujo de UI (login, filtros, paginación, creación, asignación, edición, y la ausencia real en el DOM de los botones no permitidos). Encontré y corregí tres bugs así:
  1. `Prioridad` guardado como string hacía que `sort=-prioridad` ordenara alfabéticamente en vez de por severidad — lo detecté probando el endpoint a mano; lo corregí volviendo al int nativo del enum (cubierto por test).
  2. Al generar tipos de TypeScript desde `/swagger/v1/swagger.json` (bonus, sección 7.1) noté que faltaba `SupportNonNullableReferenceTypes()` (todo string salía `nullable: true`) y que ningún DTO usaba el modificador `required`, así que **todo** campo —incluido `id`— salía opcional en el esquema publicado. Lo corregí en el backend, no lo escondí en el frontend, porque el problema real era que `/swagger` no reflejaba lo que la API realmente garantiza.
  3. Un `npm install` limpio fallaba con `ERESOLVE` por el peer dependency de `openapi-typescript` (`^5.x` vs. el `~6.0.2` del proyecto). Lo confirmé probando una instalación realmente limpia en vez de asumir que "local ya funciona", y lo arreglé con `frontend/.npmrc` (`legacy-peer-deps=true`), que corrige tanto la ruta local como la de Docker desde un solo lugar.

Verifiqué que las 52 pruebas y el build del frontend siguieran en verde después de cada uno de estos cambios.

## 3. Qué haría distinto con una semana más

Agregaría pruebas automatizadas de frontend (component tests con Vitest + Vue Testing Library, o un e2e básico con Playwright) en vez de depender solo de verificación manual en navegador. También anotaría cada acción de los controllers con `[ProducesResponseType(typeof(ErrorRespuestaDto), ...)]` para las respuestas de error, de modo que también queden documentadas en el esquema OpenAPI — hoy no aparecen ahí porque las arma el middleware de excepciones, no la firma de la acción, así que `ErrorRespuestaDto` nunca llega a `swagger.json` (lo noté generando los tipos del frontend: `ProblemaApi` tuvo que quedarse escrito a mano por esto).

## 4. Dónde me atasqué

Al construir el modal de "asignar" en el detalle de una solicitud, me di cuenta de que el contrato de 9 endpoints no incluye ninguna forma de listar los agentes de una organización — sin eso, el selector de agente de la UI no tiene de dónde sacar las opciones. Evalué inventar un input de texto para pegar un GUID a mano (mala UX, pero literal al contrato) contra agregar un endpoint mínimo fuera del contrato. Elegí agregar `GET /api/v1/usuarios/agentes`, porque sin él la acción "asignar" —parte central de RN-05— sería inutilizable desde la interfaz. Lo dejé explícito en el README, en el CHANGELOG y en el propio controller, en vez de agregarlo en silencio.
