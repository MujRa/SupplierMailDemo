namespace SupplierMail.Core;

public static class FileNameSanitizer
{
    public const string Fallback = "sin_nombre";

    public static string Sanitize(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Fallback;

        var invalid = Path.GetInvalidFileNameChars();
        var cleaned = new string(name.Trim().Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();

        return cleaned.Length == 0 ? Fallback : cleaned;
    }
}
