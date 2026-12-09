using SupplierMail.Core;

namespace SupplierMail.Core.Tests;

public class AttachmentClassifierTests
{
    [Theory]
    [InlineData("factura.pdf")]
    [InlineData("FACTURA.PDF")]
    [InlineData("foto.jpg")]
    [InlineData("foto.JPEG")]
    [InlineData("imagen.png")]
    public void IsSupported_ReturnsTrue_ForPdfAndJpg(string fileName)
    {
        Assert.True(AttachmentClassifier.IsSupported(fileName));
    }

    [Theory]
    [InlineData("programa.exe")]
    [InlineData("notas.txt")]
    [InlineData("sin_extension")]
    [InlineData("")]
    [InlineData(null)]
    public void IsSupported_ReturnsFalse_ForOtherFormatsOrEmpty(string? fileName)
    {
        Assert.False(AttachmentClassifier.IsSupported(fileName));
    }
}
