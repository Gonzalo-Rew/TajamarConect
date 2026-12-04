# TajamarConnect

Monorepo web desarrollado por un equipo de 4 personas bajo metodología estricta de **Spec-Driven Development (SDD)**.

## Stack Tecnológico

- **Contratos & Specs:** OpenAPI 3.0.3 (`specs/openapi/api.yaml`) + fichas funcionales (`specs/features/`) + modelo de dominio (`specs/domain/`).
- **Backend (`/backend`):** `.NET 9` Web API + Entity Framework Core 9 + SQL Server + **NSwag** (generación automática de DTOs e interfaces de controladores).
- **Frontend (`/frontend`):** `Vite + React + TypeScript` (modo estricto) + **Orval** (generación automática de tipos y cliente HTTP tipado).
- **Reglas para Agentes IA:** `AGENTS.md` (fuente única de verdad), `.cursorrules`, `.github/copilot-instructions.md` y `.agents/rules/sdd-workflow.md`.

---

## Estructura del Repositorio

```text
├── specs/       # Fuente única de verdad (OpenAPI, dominio y fichas de features)
├── backend/     # Solución .NET 9 Web API + EF Core (SQL Server) + NSwag
├── frontend/    # Aplicación React + Vite + TypeScript estricto + Orval
├── docs/        # Guía de flujo Git + SDD (docs/git-workflow.md)
└── .github/     # Plantilla de PR y workflow CI
```

---

## Flujo de Trabajo Git + SDD (`dev` -> `main`)

> Consulta la guía completa en [`docs/git-workflow.md`](docs/git-workflow.md).

- **Ramas protegidas:**
  - `main`: producción estable. **Solo se actualiza mediante Pull Request desde `dev`.**
  - `dev`: rama de integración continua. Todas las ramas de trabajo salen de `dev` y hacen PR a `dev`.
- **Convención de ramas:**
  - `spec/<nombre-feature>`: definir o modificar specs y `specs/openapi/api.yaml`.
  - `feat/back-<nombre-feature>`: implementación `.NET` tras aprobarse la spec en `dev`.
  - `feat/front-<nombre-feature>`: implementación Frontend tras aprobarse la spec en `dev`.
  - `fix/<descripcion>`: corrección de errores.
  - `chore/<descripcion>`: configuración, CI o dependencias.
- **Ciclo obligatorio:**
  1. `spec/<feature>` desde `dev` -> PR a `dev` (revisión cruzada Back + Front) -> merge a `dev`.
  2. `feat/back-<feature>` y `feat/front-<feature>` desde `dev` en paralelo -> `npm run codegen` -> PR a `dev`.
  3. Cuando `dev` esté probada y lista, PR de `dev` -> `main`.

---

## Quickstart Local

### Requisitos previos
- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Node.js 22+](https://nodejs.org/) y `npm`
- Instancia de SQL Server local o Docker (opcional para compilar; requerida para que `/api/health` reporte `"database": "connected"`).

### 1. Instalar dependencias y herramientas
```bash
dotnet tool restore --tool-manifest backend/.config/dotnet-tools.json
dotnet restore backend/TajamarConnect.sln
npm --prefix frontend install
```

### 2. Validar specs y regenerar código (Back + Front)
```bash
npm run spec:lint
npm run codegen
```

### 3. Verificar compilación completa
```bash
npm run verify
```

### 4. Arrancar en desarrollo local
En una terminal (Backend):
```bash
dotnet run --project backend/src/TajamarConnect.Api
```
En otra terminal (Frontend):
```bash
npm --prefix frontend run dev
```
Configura tu cadena de conexión local en `backend/src/TajamarConnect.Api/appsettings.Development.json` (o mediante `dotnet user-secrets`).
