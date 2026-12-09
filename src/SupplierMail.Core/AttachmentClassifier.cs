namespace SupplierMail.Core;

public static class AttachmentClassifier
{
    private static readonly HashSet<string> Supported =
        new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".jpg", ".jpeg", ".png" };

    public static bool IsSupported(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return false;

        return Supported.Contains(Path.GetExtension(fileName));
    }
}
