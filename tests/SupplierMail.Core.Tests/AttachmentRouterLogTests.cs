using NSubstitute;
using SupplierMail.Core;

namespace SupplierMail.Core.Tests;

public class AttachmentRouterLogTests
{
    private const string Root = "Z";
    private static readonly DateTimeOffset Now = new(2026, 12, 3, 10, 0, 0, TimeSpan.Zero);

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    [Fact]
    public void Route_RecordsSavedAttachment_InTheLog()
    {
        var store = Substitute.For<IFileStore>();
        var log = Substitute.For<IAttachmentLog>();
        var router = new AttachmentRouter(store, Root, log, new FixedTimeProvider(Now));

        var path = router.Route("Proveedor SA", "factura.pdf", new byte[] { 1, 2, 3 });

        log.Received(1).Record(Arg.Is<ProcessedAttachment>(a =>
            a.Supplier == "Proveedor SA" &&
            a.OriginalName == "factura.pdf" &&
            a.StoredPath == path &&
            a.SizeBytes == 3 &&
            a.ProcessedAtUtc == Now));
    }

    [Fact]
    public void Route_DoesNotRecord_IgnoredAttachment()
    {
        var log = Substitute.For<IAttachmentLog>();
        var router = new AttachmentRouter(Substitute.For<IFileStore>(), Root, log);

        router.Route("Proveedor SA", "programa.exe", new byte[] { 1 });

        log.DidNotReceive().Record(Arg.Any<ProcessedAttachment>());
    }

    [Fact]
    public void Route_WorksEndToEnd_WithRealSqliteLog()
    {
        using var connection = new Microsoft.Data.Sqlite.SqliteConnection("Data Source=:memory:");
        var log = new SqliteAttachmentLog(connection);
        var router = new AttachmentRouter(Substitute.For<IFileStore>(), Root, log, new FixedTimeProvider(Now));

        router.Route("Proveedor SA", "a.pdf", new byte[10]);
        router.Route("Proveedor SA", "b.jpg", new byte[5]);
        router.Route("Proveedor SA", "virus.exe", new byte[99]);   // se ignora

        var summary = Assert.Single(log.GetSummary());
        Assert.Equal(new SupplierSummary("Proveedor SA", 2, 15), summary);
    }
}
