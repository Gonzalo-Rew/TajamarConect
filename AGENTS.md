# AGENTS.md — Reglas de Ingeniería para Agentes IA (TajamarConnect)

Este repositorio sigue estrictamente **Spec-Driven Development (SDD)** con un equipo de 4 desarrolladores trabajando en paralelo sobre un monorepo (`.NET 9` Web API + SQL Server + `React + Vite + TypeScript`).

Todos los asistentes IA (Antigravity, Cursor, GitHub Copilot, Claude, Codex, etc.) **DEBEN** cumplir estas reglas sin excepción.

---

## 1. Regla de Oro: Spec First, Code Second

1. **Lectura obligatoria previa:** Antes de proponer diseño o escribir cualquier línea de código, lee siempre:
   - `specs/openapi/api.yaml` (contrato vigente de la API)
   - `specs/domain/entities.md` (modelo de dominio y tablas SQL Server)
   - `specs/features/<feature>.md` (reglas de negocio y criterios de aceptación de la tarea actual)
2. **Prohibido inventar contratos o requisitos:**
   - **NUNCA** inventes endpoints, rutas, parámetros, códigos HTTP, campos de DTO, entidades, tablas SQL ni reglas de negocio que no estén definidos explícitamente en `/specs`.
   - Si detectas que falta un endpoint, campo o comportamiento necesario para completar la tarea, **DETENTE**, señala el vacío exacto y propón primero el cambio en `/specs` dentro de una rama `spec/<nombre-feature>` nacida de `dev`.
3. **Respeto absoluto del alcance de la rama actual:**
   - En `spec/<nombre-feature>`: solo se editan archivos bajo `/specs` (y documentación si aplica). No se implementa lógica de negocio en `/backend` ni `/frontend`.
   - En `feat/back-<nombre-feature>`: solo se modifica `/backend`. Nunca alterar `specs/openapi/api.yaml` de forma unilateral dentro de una rama `feat/*`.
   - En `feat/front-<nombre-feature>`: solo se modifica `/frontend` (consumiendo únicamente el cliente tipado generado).
   - En `fix/<descripcion>`: corrección acotada; si implica cambiar el contrato de API, debe aprobarse antes la actualización de la spec.

---

## 2. Convención de Ramas (`dev` -> `main` + SDD)

- **`main`** (protegida): producción, siempre estable y desplegable. **SOLO** se actualiza mediante Pull Request desde `dev`. Nunca crear ramas de trabajo desde `main` ni hacer merge directo a `main`.
- **`dev`** (protegida): rama de integración continua del equipo. Todas las ramas de trabajo nacen de `dev` y se mergean de vuelta a `dev` mediante Pull Request.
- **`spec/<nombre-feature>`**: creación/modificación de ficha de feature y contrato OpenAPI (PR -> `dev`).
- **`feat/back-<nombre-feature>`**: implementación en `.NET` a partir de una spec ya mergeada en `dev` (PR -> `dev`).
- **`feat/front-<nombre-feature>`**: implementación en Frontend a partir de una spec ya mergeada en `dev` (PR -> `dev`).
- **`fix/<descripcion>`**: corrección de bugs (PR -> `dev`).
- **`chore/<descripcion>`**: configuración de repo, CI, dependencias o tooling (PR -> `dev`).

---

## 3. Código Generado y Sincronización de Contratos

La fuente única de verdad de contratos HTTP y DTOs es `specs/openapi/api.yaml`.

- **Archivos de solo lectura (PROHIBIDO editar a mano):**
  - `backend/src/TajamarConnect.Api/Generated/**`
  - `frontend/src/api/generated/**`
- **Regeneración obligatoria:** Cada vez que cambie `specs/openapi/api.yaml` (o tras actualizar tu rama con `dev` cuando `api.yaml` haya cambiado), ejecuta en la raíz:
  ```bash
  npm run codegen
  ```
- Nunca resuelvas conflictos de Git a mano dentro de archivos generados: resuelve primero `specs/openapi/api.yaml` y vuelve a ejecutar `npm run codegen`.

---

## 4. Estándares Técnicos Obligatorios

### Backend (`/backend`)
- Stack: `.NET 9` Web API, Entity Framework Core 9, proveedor SQL Server (`Microsoft.EntityFrameworkCore.SqlServer`).
- Los controladores deben implementar las interfaces/contratos generados por NSwag en `Generated/ApiContracts.g.cs` y devolver los DTOs generados (evitar DTOs paralelos hechos a mano para la capa HTTP).
- Mantener los cambios de esquema de base de datos alineados con `specs/domain/entities.md` y gestionados mediante migraciones de EF Core.
- No incluir cadenas de conexión con credenciales reales en el repositorio; usar `appsettings.Development.json` local, User Secrets o variables de entorno.

### Frontend (`/frontend`)
- Stack: `Vite + React + TypeScript` en modo estricto (`strict: true`, `noUncheckedIndexedAccess: true`). **Prohibido usar `any`** o silenciar errores de tipo (`@ts-ignore`, `@ts-expect-error`) para ocultar desajustes de contrato.
- Todas las llamadas HTTP deben pasar por el cliente tipado generado por Orval en `src/api/generated/` y el wrapper base `src/api/http-client.ts`. **Prohibido usar `fetch` o `axios` ad-hoc con URLs o tipos duplicados a mano.**

---

## 5. Checklist de Verificación antes de Entregar

Antes de dar por terminada una tarea o abrir una PR hacia `dev`, verifica que:
1. Los cambios cumplen 100 % con `specs/features/<feature>.md` y `specs/openapi/api.yaml`.
2. La especificación OpenAPI es válida: `npm run spec:lint`
3. Los artefactos generados están sincronizados: `npm run codegen`
4. El backend compila sin errores: `dotnet build backend/TajamarConnect.sln`
5. El frontend pasa el typecheck estricto y el build: `npm --prefix frontend run typecheck && npm --prefix frontend run build`
