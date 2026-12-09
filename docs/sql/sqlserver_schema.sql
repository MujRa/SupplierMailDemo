-- Equivalente en SQL Server del registro de adjuntos (para una implementación de producción).
-- No se ejecuta en las pruebas ni en CI: allí se usa SQLite en memoria.

IF OBJECT_ID(N'dbo.processed_attachments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.processed_attachments (
        id                BIGINT IDENTITY(1,1) CONSTRAINT PK_processed_attachments PRIMARY KEY,
        supplier          NVARCHAR(200)  NOT NULL,
        original_name     NVARCHAR(260)  NOT NULL,
        stored_path       NVARCHAR(500)  NOT NULL,
        size_bytes        BIGINT         NOT NULL,
        processed_at_utc  DATETIMEOFFSET(0) NOT NULL
    );

    CREATE INDEX IX_processed_supplier
        ON dbo.processed_attachments (supplier, processed_at_utc);
END;
GO

-- Resumen por proveedor (equivale a GetSummary)
SELECT supplier, COUNT(*) AS n, SUM(size_bytes) AS total_bytes
FROM dbo.processed_attachments
GROUP BY supplier
ORDER BY supplier;

-- Adjuntos de los últimos 7 días, de más reciente a más antiguo
SELECT supplier, original_name, stored_path, size_bytes, processed_at_utc
FROM dbo.processed_attachments
WHERE processed_at_utc >= DATEADD(DAY, -7, SYSDATETIMEOFFSET())
ORDER BY processed_at_utc DESC;

-- Proveedores con más de 100 adjuntos este mes
SELECT supplier, COUNT(*) AS n
FROM dbo.processed_attachments
WHERE processed_at_utc >= DATEFROMPARTS(YEAR(SYSDATETIMEOFFSET()), MONTH(SYSDATETIMEOFFSET()), 1)
GROUP BY supplier
HAVING COUNT(*) > 100
ORDER BY n DESC;
