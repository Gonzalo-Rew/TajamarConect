## Resumen del cambio

<!-- Describe brevemente qué se añade o modifica y enlaza la ficha en /specs/features/ -->

- **Tipo de rama:** `spec/` | `feat/back-` | `feat/front-` | `fix/` | `chore/` | `release (dev -> main)`
- **Rama destino:** `dev` *(solo las PRs de release desde `dev` apuntan a `main`)*
- **Spec asociada:** `specs/features/...`

---

## Checklist obligatorio (Spec-Driven Development)

### Contrato y Especificación
- [ ] He leído `/specs/openapi/api.yaml`, `/specs/domain/entities.md` y la ficha correspondiente en `/specs/features/`.
- [ ] No se han inventado endpoints, DTOs, tablas ni reglas de negocio fuera de `/specs`.
- [ ] Si esta PR es `spec/*`, el contrato OpenAPI pasa `npm run spec:lint` y se ha solicitado revisión cruzada (Backend + Frontend).
- [ ] Si esta PR es `feat/*`, NO modifica `specs/openapi/api.yaml` de forma unilateral.

### Código Generado y Sincronización
- [ ] No se ha editado manualmente ningún archivo dentro de `backend/src/TajamarConnect.Api/Generated/` ni `frontend/src/api/generated/`.
- [ ] Los clientes/DTOs generados están sincronizados con `specs/openapi/api.yaml` (`npm run codegen`).

### Compilación y Calidad
- [ ] Backend compila sin errores (`dotnet build backend/TajamarConnect.sln`).
- [ ] Frontend pasa comprobación de tipos estricta y build (`npm --prefix frontend run typecheck && npm --prefix frontend run build`).
- [ ] No se han incluido secretos ni credenciales reales en el repositorio.

### Control de Ramas
- [ ] Esta PR apunta a `dev` (o es una PR de promoción desde `dev` hacia `main`).
