# MesaSitec

Mesa de servicio multi-tenant. Backend en .NET 8 (EF Core + SQLite) y frontend en Vue 3 + TypeScript.

## Requisitos previos

- **.NET SDK 8.0** o superior (probado con el SDK 9.0.310 apuntando a `net8.0`).
- **Node.js 20+** y npm (probado con Node v24 / npm 11).
- No se necesita instalar SQLite, Docker ni nada adicional.

## Cómo levantar el proyecto (≤ 4 comandos, < 5 minutos)

Se necesitan dos terminales (backend y frontend corren como procesos separados).

**Terminal 1 — backend:**

```bash
cd backend/src/MesaSitec.Api
dotnet run
```

Al arrancar, la API aplica las migraciones de EF Core automáticamente y siembra la base de datos si está vacía — no hay pasos manuales. Queda escuchando en `http://localhost:5080`.

- Swagger: `http://localhost:5080/swagger`
- Health check: `http://localhost:5080/api/v1/health`

**Terminal 2 — frontend:**

```bash
cd frontend
npm install
npm run dev
```

Queda escuchando en `http://localhost:5173`.

> La configuración de desarrollo (secreto JWT, cadena de conexión, `SEED_FECHA_BASE`) ya viene con valores por defecto en `backend/src/MesaSitec.Api/appsettings.json`, pensados solo para uso local — por eso no hace falta copiar `.env.example` a mano para levantar el proyecto. Ver la sección de variables de entorno más abajo si se quiere sobreescribirlos (por ejemplo, para un despliegue real).

## Credenciales de prueba

Todas las contraseñas de los usuarios semilla son **`Sitec.2026`**.

| Email | Organización | Rol |
|---|---|---|
| `admin@norte.test` | Cooperativa Norte | Admin |
| `agente1@norte.test` | Cooperativa Norte | Agente |
| `agente2@norte.test` | Cooperativa Norte | Agente |
| `user1@norte.test` | Cooperativa Norte | Solicitante |
| `user2@norte.test` | Cooperativa Norte | Solicitante |
| `admin@sur.test` | Bufete Sur | Admin |
| `user1@sur.test` | Bufete Sur | Solicitante |

## Variables de entorno

Ver `.env.example` en la raíz. Para desarrollo local no es necesario configurarlas (ver nota arriba); son relevantes si se despliega la API en otro entorno (Railway, un servidor propio, etc.), donde sí deben inyectarse como variables de entorno reales — especialmente `Jwt__Secret`, que en `appsettings.json` es un valor de desarrollo, no apto para producción.

## Qué está implementado

- Los 9 endpoints del contrato (sección 6), con el formato de error `application/problem+json` y los `codigo` exactos exigidos.
- Las 7 reglas de negocio (RN-01 a RN-07): aislamiento por tenant vía filtro global de EF Core, máquina de estados, permisos por rol, cálculo y vencimiento de SLA, validación de agente, motivo de cierre y correlativo del código.
- Autenticación JWT (HS256, 8h, claims `sub`/`tenantId`/`rol`/`email`), BCrypt para contraseñas.
- Manejador global de excepciones: ninguna excepción no controlada llega al cliente como 500 con stack trace.
- Swagger con esquema Bearer, documentando los 9 endpoints.
- Datos semilla determinísticos (ancla `SEED_FECHA_BASE`), con las 2 organizaciones, 7 usuarios, 4 categorías por organización y 25+8 solicitudes repartidas en todos los estados y prioridades.
- 50 pruebas xUnit sobre la máquina de estados, el cálculo de SLA y la matriz de permisos.
- Frontend completo: `/login`, `/solicitudes` (filtros + búsqueda + paginación, todo server-side), `/solicitudes/nueva`, `/solicitudes/:id`, `/solicitudes/:id/editar`, con los tres estados (cargando/vacío/error) en cada vista y todos los `data-testid` de la sección 7.4 copiados literalmente. Los botones de acción no permitidos no existen en el DOM (verificado manualmente, sección 7.5).
- `tsc` (`vue-tsc --noEmit`) sin errores, cero `any` explícito.

## Qué NO está implementado / quedó fuera de alcance

- **`docker-compose.yml`**: no se incluyó. Es opcional según el enunciado; con dos procesos (`dotnet run` + `npm run dev`) el arranque ya cumple el límite de 4 comandos y 5 minutos, así que se priorizó el resto.
- **Generación de tipos TypeScript desde OpenAPI**: los DTOs del frontend se escribieron a mano (alineados 1:1 con los contratos de la sección 6) en vez de generarlos desde el `swagger.json`. Ver `DECISIONES.md`.
- **Tests automatizados de frontend** (unitarios de componentes o end-to-end): no se escribieron. Todo el frontend se verificó manualmente en navegador (login, filtros, paginación, creación, edición, transiciones, aislamiento por tenant, ausencia de botones en el DOM), pero no hay una suite propia — el enunciado no la exige explícitamente (solo exige que los `data-testid` existan para que las pruebas del evaluador puedan ejecutarse contra ellos).
- **Concurrencia en el correlativo de RN-07**: tal como el enunciado exime explícitamente, no se garantiza atomicidad bajo peticiones simultáneas.

## Endpoint adicional fuera del contrato

Se agregó `GET /api/v1/usuarios/agentes` (lista los usuarios con rol `Agente` o `Admin`, activos, de la organización del token). El enunciado no provee ninguna forma de listar agentes, y sin eso la acción `asignar` de la UI no tendría de dónde sacar las opciones del selector. Se explica con más detalle en `DECISIONES.md`.

## Estructura del repositorio

```
/
├─ README.md
├─ CHANGELOG.md
├─ DECISIONES.md
├─ .env.example
├─ backend/
│  ├─ src/
│  │  ├─ MesaSitec.Api            (controllers, middleware, Program.cs, Swagger)
│  │  ├─ MesaSitec.Aplicacion     (servicios de caso de uso, DTOs, abstracciones)
│  │  ├─ MesaSitec.Dominio        (entidades, enums, reglas de negocio puras)
│  │  └─ MesaSitec.Infraestructura (EF Core, migraciones, seed)
│  └─ tests/MesaSitec.Tests        (xUnit)
└─ frontend/
   └─ src/{api,components,views,stores,types,router,utils}
```

## Comandos útiles

```bash
# Backend
cd backend
dotnet test                 # corre las 50 pruebas xUnit
dotnet build                # compila las 5 proyectos de la solución

# Frontend
cd frontend
npm run typecheck           # vue-tsc --noEmit
npm run build               # build de producción (incluye el typecheck)
```
