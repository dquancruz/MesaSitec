# Changelog

Formato basado en [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/). Este proyecto no usa versionado semántico formal (es una entrega única para una prueba técnica); las entradas se agrupan por fecha bajo `[Unreleased]` a medida que avanza el desarrollo.

## [Unreleased]

### Added
- Estructura inicial del repositorio (`backend/`, `frontend/`), `.gitignore`, `.env.example` y este `CHANGELOG.md`.
- Solución .NET 8 con las 4 capas (`Api`/`Aplicacion`/`Dominio`/`Infraestructura`) + proyecto de tests xUnit, referencias entre proyectos y paquetes NuGet (EF Core SQLite, BCrypt, JWT Bearer, Swashbuckle).
- Capa `Dominio`: entidades (`Tenant`, `Usuario`, `Categoria`, `Solicitud`), enums, excepciones tipadas por `codigo` de error, máquina de estados (RN-02), calculadora de SLA (RN-04), política de permisos por rol (RN-03) y política de longitud de motivo (RN-06). Todo puro, sin dependencias de EF ni ASP.NET — listo para xUnit.
- Capa `Infraestructura`: `MesaSitecDbContext` (EF Core + SQLite) con filtro global de tenant vía `HasQueryFilter` (RN-01) resuelto desde `ICurrentUsuario`, migración inicial del esquema, y siembra determinística (`SeedData`) anclada a `SEED_FECHA_BASE` — 2 tenants, 7 usuarios, 4 categorías por tenant, 25 solicitudes en Cooperativa Norte y 8 en Bufete Sur cubriendo todos los estados y prioridades.
- Capa `Aplicacion`: `AuthService`, `CategoriaService` y `SolicitudService` (listar con filtro/orden/paginación server-side, detalle, crear, editar, ejecutar transición), DTOs alineados 1:1 con los contratos de la sección 6, y las abstracciones `IAppDbContext`/`IJwtTokenGenerator` para no acoplar Aplicacion a EF Core ni a la librería de JWT.

### Fixed
- `Prioridad` se guarda como el int nativo del enum (no como string) para que `ORDER BY prioridad` refleje el orden semántico exigido (Critica > Alta > Media > Baja) en vez de orden alfabético.
