using Microsoft.Data.Sqlite;
using SupplierMail.Core;

namespace SupplierMail.Core.Tests;

/// <summary>
/// Pruebas de integración: usan SQLite real en memoria (sin servidor, sin archivos).
/// Cada prueba obtiene una base de datos nueva y vacía.
/// </summary>
public class SqliteAttachmentLogTests : IDisposable
{
    private static readonly DateTimeOffset T1 = new(2026, 12, 3, 10, 0, 0, TimeSpan.Zero);

    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly SqliteAttachmentLog _log;

    public SqliteAttachmentLogTests()
    {
        _log = new SqliteAttachmentLog(_connection);
    }

    public void Dispose() => _connection.Dispose();

    private static ProcessedAttachment Item(string supplier, string name, long size, DateTimeOffset at) =>
        new(supplier, name, Path.Combine("Z", supplier, name), size, at);

    [Fact]
    public void Record_ThenGetBySupplier_ReturnsSameData()
    {
        var item = Item("Proveedor SA", "factura.pdf", 100, T1);

        _log.Record(item);

        var result = _log.GetBySupplier("Proveedor SA");
        Assert.Single(result);
        Assert.Equal(item, result[0]);
    }

    [Fact]
    public void GetBySupplier_OnlyReturnsThatSupplier_InChronologicalOrder()
    {
        _log.Record(Item("A", "2.pdf", 1, T1.AddMinutes(5)));
        _log.Record(Item("A", "1.pdf", 1, T1));
        _log.Record(Item("B", "x.pdf", 1, T1));

        var result = _log.GetBySupplier("A");

        Assert.Equal(new[] { "1.pdf", "2.pdf" }, result.Select(r => r.OriginalName));
    }

    [Fact]
    public void GetSummary_GroupsBySupplier_CountingAndSumming()
    {
        _log.Record(Item("A", "1.pdf", 100, T1));
        _log.Record(Item("A", "2.pdf", 50, T1));
        _log.Record(Item("B", "3.pdf", 7, T1));

        var summary = _log.GetSummary();

        Assert.Equal(2, summary.Count);
        Assert.Equal(new SupplierSummary("A", 2, 150), summary[0]);
        Assert.Equal(new SupplierSummary("B", 1, 7), summary[1]);
    }

    [Fact]
    public void GetSummary_IsEmpty_WhenNothingRecorded()
    {
        Assert.Empty(_log.GetSummary());
    }

    [Fact]
    public void Record_UsesParameters_SoMaliciousTextIsStoredAsPlainText()
    {
        const string evil = "x'; DROP TABLE processed_attachments; --";

        _log.Record(Item(evil, "a.pdf", 1, T1));

        var summary = _log.GetSummary();           // la tabla sigue existiendo
        Assert.Equal(evil, Assert.Single(summary).Supplier);
    }

    [Fact]
    public void CreatingTheLogTwice_OnTheSameConnection_DoesNotFail()
    {
        var second = new SqliteAttachmentLog(_connection);

        Assert.Empty(second.GetSummary());
    }
}
