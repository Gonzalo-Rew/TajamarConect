# Feature NN: <Nombre de la Feature>

- **Estado:** Borrador | En Revisión | Aprobada en `dev` | En `main`
- **Rama Spec:** `spec/<nombre-feature>`
- **Ramas de Implementación:** `feat/back-<nombre-feature>` · `feat/front-<nombre-feature>`
- **Autor(es):** <Nombre>
- **Revisores (Back + Front):** <Dev Back>, <Dev Front>

---

## 1. Objetivo y Contexto
Describe qué problema de negocio o técnico resuelve esta feature y por qué existe.

## 2. Alcance
### Incluye
- Elemento 1
- Elemento 2

### No incluye (Fuera de alcance)
- Elemento explícitamente excluido para evitar *scope creep*.

---

## 3. Reglas de Negocio y Validaciones
1. Regla verificable 1.
2. Regla verificable 2.
3. Casos límite y manejo de errores esperado.

---

## 4. Contrato API (Referencia a `specs/openapi/api.yaml`)
Lista los endpoints y esquemas añadidos o modificados en `specs/openapi/api.yaml`:

| Método | Ruta | `operationId` | Códigos HTTP | Notas |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/...` | `get...` | `200`, `400`, `404` | Descripción breve |

---

## 5. Impacto en Dominio / Base de Datos (`specs/domain/entities.md`)
- Tablas nuevas o modificadas en SQL Server: (indicar `Ninguno` si no aplica).
- Índices, claves foráneas o restricciones relevantes.

---

## 6. Requisitos de UI / UX (Frontend)
- Pantallas o componentes afectados.
- Estados obligatorios: carga (*loading*), vacío (*empty*), éxito (*success*) y error (*error*).

---

## 7. Criterios de Aceptación (Verificables)
- [ ] **CA-1:** Dado `<contexto>`, cuando `<acción>`, entonces `<resultado observable>`.
- [ ] **CA-2:** Dado `<contexto de error>`, cuando `<acción>`, entonces `<código HTTP y comportamiento en UI>`.
- [ ] **CA-3:** `npm run spec:lint` y `npm run verify` pasan sin errores.
