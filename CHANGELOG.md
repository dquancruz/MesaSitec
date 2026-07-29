# Changelog

Formato basado en [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/). Este proyecto no usa versionado semántico formal (es una entrega única para una prueba técnica); las entradas se agrupan por fecha bajo `[Unreleased]` a medida que avanza el desarrollo.

## [Unreleased]

### Added
- Estructura inicial del repositorio (`backend/`, `frontend/`), `.gitignore`, `.env.example` y este `CHANGELOG.md`.
- Solución .NET 8 con las 4 capas (`Api`/`Aplicacion`/`Dominio`/`Infraestructura`) + proyecto de tests xUnit, referencias entre proyectos y paquetes NuGet (EF Core SQLite, BCrypt, JWT Bearer, Swashbuckle).
- Capa `Dominio`: entidades (`Tenant`, `Usuario`, `Categoria`, `Solicitud`), enums, excepciones tipadas por `codigo` de error, máquina de estados (RN-02), calculadora de SLA (RN-04), política de permisos por rol (RN-03) y política de longitud de motivo (RN-06). Todo puro, sin dependencias de EF ni ASP.NET — listo para xUnit.
- Capa `Infraestructura`: `MesaSitecDbContext` (EF Core + SQLite) con filtro global de tenant vía `HasQueryFilter` (RN-01) resuelto desde `ICurrentUsuario`, migración inicial del esquema, y siembra determinística (`SeedData`) anclada a `SEED_FECHA_BASE` — 2 tenants, 7 usuarios, 4 categorías por tenant, 25 solicitudes en Cooperativa Norte y 8 en Bufete Sur cubriendo todos los estados y prioridades.
- Capa `Aplicacion`: `AuthService`, `CategoriaService` y `SolicitudService` (listar con filtro/orden/paginación server-side, detalle, crear, editar, ejecutar transición), DTOs alineados 1:1 con los contratos de la sección 6, y las abstracciones `IAppDbContext`/`IJwtTokenGenerator` para no acoplar Aplicacion a EF Core ni a la librería de JWT.

- Capa `Api`: los 9 endpoints del contrato (`auth/login`, `me`, `categorias`, `solicitudes` con sus variantes), autenticación JWT Bearer con eventos personalizados para 401/403 en `application/problem+json`, manejo global de excepciones (`DominioExceptionHandler` + `ExcepcionGenericaHandler`, ninguna excepción no controlada llega como 500 con stack trace), Swagger en `/swagger` con esquema Bearer, y CORS habilitado para `http://localhost:5173`.

### Fixed
- `Prioridad` se guarda como el int nativo del enum (no como string) para que `ORDER BY prioridad` refleje el orden semántico exigido (Critica > Alta > Media > Baja) en vez de orden alfabético.
- Las fechas leídas desde SQLite volvían con `DateTimeKind.Unspecified` (SQLite no conserva el Kind), lo que hacía que `System.Text.Json` omitiera el sufijo `Z` exigido por el contrato. Se agregó un `ValueConverter` global que re-etiqueta toda fecha como UTC al leerla.

- Suite de xUnit (50 pruebas) cubriendo la máquina de estados completa (RN-02, cada transición válida e inválida), el cálculo de SLA con los ejemplos literales del enunciado y el vencimiento (RN-04), la matriz de permisos por rol (RN-03) y la política de motivo mínimo (RN-06). `dotnet test` en verde.

- Frontend Vue 3 (`<script setup>` + TypeScript `strict`, Vite, Pinia, Vue Router, Tailwind v4): vistas `/login`, `/solicitudes`, `/solicitudes/nueva`, `/solicitudes/:id`, `/solicitudes/:id/editar`; cliente HTTP único (Axios) con inyección de token y redirección a `/login` en 401; estados de carga/vacío/error en cada vista; visibilidad de botones de acción vía `v-if` (nunca deshabilitados) replicando RN-02/RN-03 en `utils/acciones.ts`; todos los `data-testid` de la sección 7.4 copiados literalmente.
- Endpoint adicional `GET /api/v1/usuarios/agentes` (fuera del contrato original de 9 endpoints): el enunciado no provee ninguna forma de listar agentes, y sin eso la acción "asignar" sería imposible de usar desde la UI. Documentado como decisión deliberada.

### Verificado manualmente
- Backend: login, `/me`, aislamiento por tenant (RN-01, 404 cruzando organizaciones), flujo completo de transiciones (RN-02), agente inválido (RN-05), motivo requerido (RN-06), validación de campos (422 `VALIDACION`), orden semántico de prioridad, y que Swagger documenta los 9 endpoints.
- Frontend, de punta a punta en navegador real: login, listado con filtros y paginación (formato exacto `Página X de Y — Z resultados`), creación con validación cliente, detalle con transición "asignar" (incluyendo el selector de agentes poblado desde el nuevo endpoint), edición con datos precargados, aislamiento por tenant (404 al navegar directo a una solicitud de otra organización), y ausencia total en el DOM (no solo oculta) de los `btn-accion-*` no permitidos para un Solicitante en estado `Nueva`.
- `vue-tsc --noEmit` y `npm run build` sin errores; cero `any` explícito en el código propio.
