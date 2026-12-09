namespace SupplierMail.Core;

/// <summary>Registro de un adjunto ya guardado.</summary>
public sealed record ProcessedAttachment(
    string Supplier,
    string OriginalName,
    string StoredPath,
    long SizeBytes,
    DateTimeOffset ProcessedAtUtc);

/// <summary>Resumen por proveedor: nº de adjuntos y bytes totales.</summary>
public sealed record SupplierSummary(string Supplier, int Count, long TotalBytes);
