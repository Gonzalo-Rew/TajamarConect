---
description: Reglas obligatorias de Spec-Driven Development y flujo Git (dev -> main) para TajamarConnect.
---

# Regla de Workspace: Spec-Driven Development (SDD)

Este repositorio aplica **Spec-Driven Development** estricto con 4 desarrolladores en paralelo.
Consulta y obedece íntegramente `AGENTS.md` en la raíz del proyecto.

Recordatorios críticos en cada turno:
1. Lee `specs/openapi/api.yaml`, `specs/domain/entities.md` y la ficha en `specs/features/` antes de proponer o editar código.
2. Jamás inventes endpoints, campos, DTOs, tablas o reglas que no figuren en `/specs`.
3. Jamás edites a mano `backend/src/TajamarConnect.Api/Generated/**` ni `frontend/src/api/generated/**`; usa `npm run codegen`.
4. Todas las ramas de trabajo (`spec/*`, `feat/back-*`, `feat/front-*`, `fix/*`, `chore/*`) parten de `dev` y abren PR hacia `dev`. Solo una PR de `dev` -> `main` actualiza `main`.
