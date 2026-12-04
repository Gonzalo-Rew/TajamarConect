# Flujo de Trabajo Git + Spec-Driven Development (SDD)

Este documento define el flujo oficial de trabajo para el equipo de **4 desarrolladores** de **TajamarConnect**. Combina un flujo **GitHub Flow con rama de integración (`dev` -> `main`)** adaptado a **Spec-Driven Development (SDD)** para que Backend y Frontend trabajen en paralelo sin bloquearse ni romper contratos.

---

## 1. Ramas Protegidas y Estrategia de Promoción

| Rama | Rol | Reglas de protección recomendadas en GitHub |
| :--- | :--- | :--- |
| **`main`** | Producción / versión estable siempre desplegable | **SOLO** recibe Pull Requests desde `dev`. Sin push directo, sin force-push, CI obligatorio en verde, al menos 1 aprobación. |
| **`dev`** | Rama principal de integración continua del equipo | Recibe todas las PRs de `spec/*`, `feat/back-*`, `feat/front-*`, `fix/*` y `chore/*`. Sin push directo, sin force-push, CI obligatorio en verde, al menos 1 aprobación (revisión cruzada Back + Front en `spec/*`). |

> **Regla absoluta:** Ningún desarrollador crea ramas desde `main` ni mergea código directamente en `main`. Todo nace en `dev`, se integra y valida en `dev`, y únicamente cuando el bloque de trabajo está estable se promueve mediante una PR de **`dev` -> `main`**.

---

## 2. Convención de Nombres de Ramas

Todas las ramas de trabajo nacen desde `dev` actualizada y vuelven a `dev` por Pull Request:

| Prefijo | Formato | Responsable | Alcance permitido |
| :--- | :--- | :--- | :--- |
| `spec/` | `spec/<nombre-feature>` | Quien especifica la feature | `/specs/**` (ficha de feature, dominio y `openapi/api.yaml`) |
| `feat/back-` | `feat/back-<nombre-feature>` | Dev Backend (.NET) | `/backend/**` |
| `feat/front-` | `feat/front-<nombre-feature>` | Dev Frontend (TS) | `/frontend/**` |
| `fix/` | `fix/<descripcion-corta>` | Cualquier dev | Corrección puntual del bug afectado |
| `chore/` | `chore/<descripcion-corta>` | Cualquier dev | Infraestructura, CI, tooling, docs, dependencias |

**Formato:** `kebab-case` (minúsculas y guiones), sin tildes ni espacios.  
Ejemplos válidos: `spec/user-profile`, `feat/back-user-profile`, `feat/front-user-profile`, `fix/health-sql-timeout`.

---

## 3. Ciclo de Vida Obligatorio de una Feature

```mermaid
flowchart LR
    DEV0["dev actualizada"] --> S1["1. Rama spec/mi-feature"]
    S1 --> S2["2. Redactar feature.md + api.yaml"]
    S2 --> S3["3. PR spec -> dev (Revisión Back + Front)"]
    S3 --> DEV1["4. Merge Spec en dev"]
    DEV1 --> B1["5a. Rama feat/back-mi-feature"]
    DEV1 --> F1["5b. Rama feat/front-mi-feature"]
    B1 --> B2["codegen:back + Código .NET + PR -> dev"]
    F1 --> F2["codegen:front + Código TS + PR -> dev"]
    B2 --> DEV2["6. Integración en dev (CI verde)"]
    F2 --> DEV2
    DEV2 --> REL["7. PR de Release: dev -> main"]
    REL --> MAIN["main (Desplegable)"]
```

### Fase 1: Definir el Contrato (`spec/<nombre-feature>`)
1. Actualiza tu rama `dev` local y crea la rama de especificación:
   ```bash
   git checkout dev
   git pull origin dev
   git checkout -b spec/<nombre-feature>
   ```
2. Copia `specs/_template-feature.md` a `specs/features/<NN>-<nombre-feature>.md` y documenta el objetivo, reglas de negocio, casos límite y criterios de aceptación.
3. Actualiza `specs/openapi/api.yaml` con las rutas, DTOs, parámetros, códigos HTTP y respuestas de error exactas.
4. Si la feature añade o cambia entidades persistentes, actualiza `specs/domain/entities.md`.
5. Valida la sintaxis y reglas del contrato OpenAPI:
   ```bash
   npm run spec:lint
   ```
6. Haz commit y sube la rama:
   ```bash
   git add specs/
   git commit -m "spec(<nombre-feature>): define contrato OpenAPI y requisitos"
   git push -u origin spec/<nombre-feature>
   ```

### Fase 2: Revisión Cruzada y Merge de la Spec a `dev`
1. Abre una Pull Request de **`spec/<nombre-feature>` -> `dev`**.
2. Asigna como revisores a **al menos 1 compañero de Backend y 1 de Frontend**.
3. Se valida que el contrato cubre las necesidades de la UI, es viable en .NET/SQL Server y define correctamente validaciones y errores.
4. Con CI en verde y aprobación, se mergea a **`dev`**.

### Fase 3: Implementación en Paralelo (`feat/back-*` y `feat/front-*`)
Con la spec ya en `dev`, Backend y Frontend arrancan **a la vez sin bloquearse**:

- **Dev Backend:**
  ```bash
  git checkout dev && git pull origin dev
  git checkout -b feat/back-<nombre-feature>
  npm run codegen:back
  ```
  Implementa el controlador (cumpliendo las interfaces/DTOs generados en `Generated/ApiContracts.g.cs`), lógica, DbContext/migraciones EF Core y pruebas.

- **Dev Frontend:**
  ```bash
  git checkout dev && git pull origin dev
  git checkout -b feat/front-<nombre-feature>
  npm run codegen:front
  ```
  Implementa componentes y vistas usando exclusivamente las funciones y tipos generados por Orval en `frontend/src/api/generated/`.

### Fase 4: Verificación y PR a `dev`
1. Antes de subir, ejecuta las validaciones locales:
   ```bash
   npm run verify
   ```
2. Sube tu rama y abre Pull Request hacia **`dev`** completando todos los puntos de `.github/pull_request_template.md`.
3. Tras al menos 1 aprobación y CI verde, se mergea a **`dev`**.

### Fase 5: Promoción a Producción (`dev` -> `main`)
Cuando las features integradas en `dev` (tanto back como front) se hayan probado juntas y el equipo decida consolidar una versión estable:
1. Abre una Pull Request de **`dev` -> `main`** (título sugerido: `release: <resumen o versión>`).
2. Verifica que el CI completo pasa en verde y revisa el listado de features incluidas.
3. Un compañero aprueba la PR y se hace **Merge commit** (no squash, para conservar el historial sincronizado entre `dev` y `main`).

---

## 4. ¿Qué hacer si el contrato necesita cambios a mitad de desarrollo?

Si durante `feat/back-*` o `feat/front-*` descubres que falta un campo o endpoint:
1. **No** modifiques `specs/openapi/api.yaml` a escondidas dentro de tu rama `feat/*`.
2. Abre una rama rápida `spec/<nombre-feature>-update` desde `dev` con el ajuste mínimo de contrato y haz PR a `dev` con validación del otro rol (back/front).
3. Una vez mergeado en `dev`, ambos desarrolladores sincronizan su rama y regeneran tipos:
   ```bash
   git fetch origin
   git rebase origin/dev
   npm run codegen
   ```

---

## 5. Resolución de Conflictos

- **En `specs/openapi/api.yaml`:** mantén `paths` y `components.schemas` ordenados alfabéticamente para reducir colisiones entre los 4 desarrolladores.
- **En archivos generados (`ApiContracts.g.cs` o `frontend/src/api/generated/*`):** **NUNCA** resuelvas conflictos manualmente. Resuelve únicamente `specs/openapi/api.yaml` tras el rebase con `dev` y ejecuta:
  ```bash
  npm run codegen
  ```

---

## 6. Convención de Commits (Conventional Commits)

- `spec(<scope>): define contrato OpenAPI para <feature>`
- `feat(back): implementa endpoint <recurso>`
- `feat(front): implementa vista <recurso>`
- `fix(<scope>): corrige <problema>`
- `chore(<scope>): actualiza tooling o CI`
- `docs: actualiza documentación de flujo`
