using SupplierMail.Core;

namespace SupplierMail.Core.Tests;

public class FileNameSanitizerTests
{
    [Fact]
    public void Sanitize_ReplacesInvalidCharacters()
    {
        var result = FileNameSanitizer.Sanitize("factura/2024.pdf");

        Assert.Equal("factura_2024.pdf", result);
    }

    [Fact]
    public void Sanitize_TrimsSpaces()
    {
        Assert.Equal("a.pdf", FileNameSanitizer.Sanitize("  a.pdf  "));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Sanitize_ReturnsFallback_WhenEmpty(string? name)
    {
        Assert.Equal(FileNameSanitizer.Fallback, FileNameSanitizer.Sanitize(name));
    }
}
