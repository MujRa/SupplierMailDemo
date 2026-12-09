using NSubstitute;
using SupplierMail.Core;

namespace SupplierMail.Core.Tests;

public class AttachmentRouterTests
{
    private const string Root = "Z";

    [Fact]
    public void Route_SavesSupportedAttachment_InSupplierFolder()
    {
        // Arrange
        var store = Substitute.For<IFileStore>();
        var router = new AttachmentRouter(store, Root);
        var content = new byte[] { 1, 2, 3 };

        // Act
        var result = router.Route("Proveedor SA", "factura.pdf", content);

        // Assert
        var expected = Path.Combine(Root, "Proveedor SA", "factura.pdf");
        Assert.Equal(expected, result);
        store.Received(1).Save(expected, content);
    }

    [Fact]
    public void Route_IgnoresUnsupportedAttachment()
    {
        var store = Substitute.For<IFileStore>();
        var router = new AttachmentRouter(store, Root);

        var result = router.Route("Proveedor SA", "programa.exe", new byte[] { 1 });

        Assert.Null(result);
        store.DidNotReceive().Save(Arg.Any<string>(), Arg.Any<byte[]>());
    }

    [Fact]
    public void Route_AddsSuffix_WhenFileAlreadyExists()
    {
        var store = Substitute.For<IFileStore>();
        var original = Path.Combine(Root, "Proveedor SA", "factura.pdf");
        store.Exists(original).Returns(true);   // el resto devuelve false por defecto
        var router = new AttachmentRouter(store, Root);

        var result = router.Route("Proveedor SA", "factura.pdf", new byte[] { 1 });

        Assert.Equal(Path.Combine(Root, "Proveedor SA", "factura_1.pdf"), result);
    }

    [Fact]
    public void Route_Throws_WhenContentIsNull()
    {
        var router = new AttachmentRouter(Substitute.For<IFileStore>(), Root);

        Assert.Throws<ArgumentNullException>(() => router.Route("P", "a.pdf", null!));
    }
}
