using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace SupplierMail.Core;

public class SqliteAttachmentLog : IAttachmentLog
{
    private readonly SqliteConnection _connection;

    /// <param name="connection">Conexión SQLite. Si está cerrada, se abre aquí.
    /// Con ":memory:" la base de datos vive mientras la conexión siga abierta.</param>
    public SqliteAttachmentLog(SqliteConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
        if (_connection.State != ConnectionState.Open)
            _connection.Open();

        EnsureSchema();
    }

    private void EnsureSchema()
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS processed_attachments (
                id                INTEGER PRIMARY KEY AUTOINCREMENT,
                supplier          TEXT    NOT NULL,
                original_name     TEXT    NOT NULL,
                stored_path       TEXT    NOT NULL,
                size_bytes        INTEGER NOT NULL,
                processed_at_utc  TEXT    NOT NULL
            );
            CREATE INDEX IF NOT EXISTS ix_processed_supplier
                ON processed_attachments (supplier, processed_at_utc);
            """;
        cmd.ExecuteNonQuery();
    }

    public void Record(ProcessedAttachment attachment)
    {
        ArgumentNullException.ThrowIfNull(attachment);

        using var cmd = _connection.CreateCommand();
        cmd.CommandText = """
            INSERT INTO processed_attachments
                (supplier, original_name, stored_path, size_bytes, processed_at_utc)
            VALUES (@supplier, @original, @path, @size, @at);
            """;
        cmd.Parameters.AddWithValue("@supplier", attachment.Supplier);
        cmd.Parameters.AddWithValue("@original", attachment.OriginalName);
        cmd.Parameters.AddWithValue("@path", attachment.StoredPath);
        cmd.Parameters.AddWithValue("@size", attachment.SizeBytes);
        cmd.Parameters.AddWithValue("@at", attachment.ProcessedAtUtc.ToString("o", CultureInfo.InvariantCulture));
        cmd.ExecuteNonQuery();
    }

    public IReadOnlyList<ProcessedAttachment> GetBySupplier(string supplier)
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = """
            SELECT supplier, original_name, stored_path, size_bytes, processed_at_utc
            FROM processed_attachments
            WHERE supplier = @supplier
            ORDER BY processed_at_utc, id;
            """;
        cmd.Parameters.AddWithValue("@supplier", supplier);

        var result = new List<ProcessedAttachment>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new ProcessedAttachment(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetInt64(3),
                DateTimeOffset.Parse(reader.GetString(4), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind)));
        }
        return result;
    }

    public IReadOnlyList<SupplierSummary> GetSummary()
    {
        using var cmd = _connection.CreateCommand();
        cmd.CommandText = """
            SELECT supplier, COUNT(*) AS n, SUM(size_bytes) AS total
            FROM processed_attachments
            GROUP BY supplier
            ORDER BY supplier;
            """;

        var result = new List<SupplierSummary>();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            result.Add(new SupplierSummary(reader.GetString(0), reader.GetInt32(1), reader.GetInt64(2)));
        return result;
    }
}
