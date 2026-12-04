# Instrucciones de GitHub Copilot — TajamarConnect

Sigue obligatoriamente todas las reglas definidas en `AGENTS.md` en la raíz del repositorio:

- **Spec First, Code Second:** Lee `specs/openapi/api.yaml`, `specs/domain/entities.md` y `specs/features/<feature>.md` antes de generar código.
- **No inventes contratos:** Nunca añadas endpoints, DTOs, tablas o reglas fuera de `/specs`.
- **No edites archivos generados:** `backend/src/TajamarConnect.Api/Generated/**` y `frontend/src/api/generated/**` solo se actualizan con `npm run codegen`.
- **Ramas:** Todo desarrollo sale de `dev` (`spec/*`, `feat/back-*`, `feat/front-*`, `fix/*`, `chore/*`) y hace PR a `dev`. `main` solo se actualiza desde `dev`.
- **Tipos estrictos:** En frontend no uses `any` ni llamadas HTTP fuera de `frontend/src/api/generated/`.
