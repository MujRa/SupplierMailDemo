# SupplierMailDemo — proyecto de práctica con xUnit

Versión reducida de la lógica de tu herramienta de correos de proveedores:
clasifica adjuntos (PDF/JPG), limpia nombres de archivo y decide la carpeta de destino
sin pisar archivos existentes. La lógica está separada del disco (`IFileStore`)
para poder probarla sin tocar archivos reales.

## Requisitos
- .NET SDK 10 (https://dotnet.microsoft.com/download)

## Estructura (los .csproj están dentro de las subcarpetas, no en la raíz)
```
SupplierMailDemo/
├── src/SupplierMail.Core/SupplierMail.Core.csproj
└── tests/SupplierMail.Core.Tests/SupplierMail.Core.Tests.csproj
```

## Ejecutar las pruebas
```
cd tests/SupplierMail.Core.Tests
dotnet test
```
(La primera vez descarga los paquetes NuGet.)

## Qué aprender aquí
| Concepto | Dónde verlo |
|---|---|
| `[Fact]` (una prueba) | `FileNameSanitizerTests` |
| `[Theory]` + `[InlineData]` (varios casos) | `AttachmentClassifierTests` |
| Arrange-Act-Assert | `AttachmentRouterTests` |
| Dobles con NSubstitute (`Substitute.For`, `Returns`, `Received`) | `AttachmentRouterTests` |
| Excepciones (`Assert.Throws`) | `Route_Throws_WhenContentIsNull` |

## Ejercicios (en este orden)
1. **Romper para ver fallar:** cambia `.pdf` por `.pfd` en `AttachmentClassifier` y ejecuta `dotnet test`. Observa qué pruebas fallan y por qué. Revierte.
2. **TDD básico:** escribe primero una prueba que exija soportar `.png`, ve cómo falla, y luego cambia el código para que pase.
3. **Caso límite:** ¿qué pasa si dos adjuntos duplicados llegan seguidos (`_1`, `_2`)? Escribe la prueba (hay que simular `Exists` para ambas rutas).
4. **Tu código real:** extrae una función de tu herramienta de Outlook a una librería de clases y escríbele 3 pruebas.
5. **Con un agente (más adelante):** pide a Claude/ChatGPT que proponga pruebas adicionales para `AttachmentRouter` y revisa cada una: ¿puede fallar?, ¿comprueba algo útil?

## Parte SQL (datos)
- `SqliteAttachmentLog` guarda cada adjunto en la tabla `processed_attachments` y consulta con `WHERE` y `GROUP BY`, siempre con parámetros.
- `SqliteAttachmentLogTests` son pruebas de integración con SQLite real en memoria.
- `docs/sql/sqlserver_schema.sql` trae el esquema equivalente y tres consultas para SQL Server (no se ejecutan en CI).

Ejercicios SQL:
6. Añade el método `GetLastDays(int days)` al registro: primero la prueba (usa fechas fijas), luego el SQL.
7. Cambia `AddWithValue` por concatenación de texto en `Record` y ejecuta `dotnet test`: ¿qué prueba falla y por qué? Revierte.
8. Escribe una consulta que devuelva el proveedor con más bytes guardados y añade su prueba.

## Integración continua (GitHub Actions)
El archivo `.github/workflows/ci.yml` compila y ejecuta las pruebas en GitHub en cada
`push` o `pull request` a `main`.

Para activarlo:
1. Crea un repositorio nuevo en GitHub (por ejemplo `SupplierMailDemo`).
2. En esta carpeta: `git init`, `git add .`, `git commit -m "Primer commit"`,
   `git branch -M main`, `git remote add origin <URL-de-tu-repo>`, `git push -u origin main`.
3. En la pestaña **Actions** del repositorio verás el flujo ejecutándose.
4. Ejercicio: cambia una prueba para que falle, haz push y observa el ✗ rojo. Corrígela y observa el ✓ verde.

Documentación de arquitectura: `docs/ARCHITECTURE.md` (incluye diagrama Mermaid, que GitHub dibuja automáticamente).

## Regla de oro
Una prueba que nunca puede fallar no sirve. Antes de confiar en una prueba, rómpela a propósito una vez.
