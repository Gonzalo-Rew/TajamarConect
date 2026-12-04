# Modelo de Dominio y Base de Datos (SQL Server)

Este documento es el registro vivo de entidades persistentes, tablas y convenciones de base de datos para **TajamarConnect**.

> **Regla SDD:** Ninguna entidad o tabla puede añadirse a `AppDbContext` sin haber sido aprobada previamente aquí dentro de una rama `spec/<nombre-feature>`.

---

## Convenciones SQL Server & EF Core

- **Motor:** Microsoft SQL Server (`Microsoft.EntityFrameworkCore.SqlServer`).
- **Esquema por defecto:** `dbo`.
- **Claves primarias:** `Id` (`uniqueidentifier` / `Guid` o `int` identity, definido explícitamente por entidad).
- **Auditoría estándar (cuando aplique):** `CreatedAtUtc` (`datetime2`), `UpdatedAtUtc` (`datetime2`).
- **Nombres de tablas:** PascalCase en plural (ej. `Users`, `Events`).
- **Migraciones:** gestionadas siempre mediante `dotnet ef migrations add <Nombre>` desde `backend/src/TajamarConnect.Api`.

---

## Entidades Registradas

*(Aún no hay entidades registradas. Añade aquí las tablas y propiedades al aprobar cada rama `spec/<nombre-feature>`.)*
