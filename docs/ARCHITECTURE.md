# Arquitectura — SupplierMailDemo

## Objetivo
Recibir adjuntos de correos de proveedores y guardarlos en la carpeta correcta,
sin sobrescribir archivos y descartando formatos no admitidos. Es una versión
didáctica de una herramienta real en producción.

## Flujo

```mermaid
flowchart LR
    A[Correo de proveedor<br/>Outlook] --> B[Adjunto: nombre + contenido]
    B --> C{AttachmentClassifier<br/>¿PDF o JPG?}
    C -- No --> D[Se ignora]
    C -- Sí --> E[FileNameSanitizer<br/>limpia nombre]
    E --> F[AttachmentRouter<br/>calcula ruta destino]
    F --> G{IFileStore.Exists}
    G -- Existe --> H[Añade sufijo _1, _2...]
    H --> G
    G -- Libre --> I[IFileStore.Save]
    I --> J[(Carpeta de red<br/>por proveedor)]
    I --> K[IAttachmentLog.Record]
    K --> L[(Base de datos<br/>processed_attachments)]
```

## Componentes
| Componente | Responsabilidad | Depende de |
|---|---|---|
| `AttachmentClassifier` | Decide si un adjunto se procesa (PDF/JPG) | — |
| `FileNameSanitizer` | Sustituye caracteres no válidos en nombres | — |
| `AttachmentRouter` | Calcula la ruta final y evita colisiones | `IFileStore` |
| `IFileStore` | Frontera con el disco | (implementación externa) |
| `IAttachmentLog` | Frontera con la base de datos: registrar y consultar adjuntos | (implementación externa) |
| `SqliteAttachmentLog` | Implementación SQL (tabla, índice, INSERT, GROUP BY) | `Microsoft.Data.Sqlite` |

## Decisiones de diseño
1. **El disco queda detrás de una interfaz (`IFileStore`).** La lógica se prueba sin tocar archivos reales; las pruebas usan un doble (NSubstitute). Coste: una interfaz extra.
2. **La lógica vive en una librería de clases**, separada de la interfaz de usuario. Se puede probar y reutilizar desde WinForms, un servicio o una API.
3. **Nunca se sobrescribe.** Si el archivo existe, se añade un sufijo numérico. Es más seguro que perder un adjunto.
4. **Formatos admitidos en una lista cerrada** (`.pdf`, `.jpg`, `.jpeg`). Más seguro que bloquear solo los peligrosos.

5. **Registro en base de datos tras una interfaz (`IAttachmentLog`).** El router no sabe qué motor SQL hay detrás. Las pruebas de integración usan SQLite en memoria (rápidas, sin servidor); producción podría usar SQL Server con el esquema de `docs/sql/sqlserver_schema.sql`. Riesgo asumido: SQLite y SQL Server no son idénticos (tipos de fecha, sintaxis), por lo que una implementación SQL Server necesitaría sus propias pruebas contra un servidor real.
6. **Consultas siempre parametrizadas** (`@supplier`, etc.), nunca texto concatenado. Hay una prueba que intenta inyectar `DROP TABLE`.
7. **El tiempo se inyecta (`TimeProvider`)** para que las pruebas sean deterministas.

## Calidad y entrega
- **Pruebas:** xUnit + NSubstitute (`tests/`).
- **Integración continua:** GitHub Actions (`.github/workflows/ci.yml`) restaura, compila y ejecuta las pruebas en cada push y pull request a `main`, y guarda los resultados como artefacto.

## Fuera de alcance (a propósito)
Lectura real de Outlook, implementación de `IFileStore` sobre disco/red, implementación de `IAttachmentLog` sobre SQL Server, registro de eventos (logging) y gestión de errores de red.
