namespace SupplierMail.Core;

/// <summary>
/// Registro persistente de adjuntos procesados. En las pruebas se usa SQLite en memoria;
/// en producción podría implementarse sobre SQL Server (ver docs/sql/sqlserver_schema.sql).
/// </summary>
public interface IAttachmentLog
{
    void Record(ProcessedAttachment attachment);
    IReadOnlyList<ProcessedAttachment> GetBySupplier(string supplier);
    IReadOnlyList<SupplierSummary> GetSummary();
}
