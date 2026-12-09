namespace SupplierMail.Core;

/// <summary>
/// Decide dónde se guarda el adjunto de un proveedor:
/// &lt;raíz&gt;\&lt;proveedor&gt;\&lt;archivo&gt;. Ignora formatos no admitidos,
/// evita sobrescribir archivos existentes (añade _1, _2...) y, si se le da
/// un registro, anota cada adjunto guardado.
/// </summary>
public class AttachmentRouter
{
    private readonly IFileStore _store;
    private readonly string _rootFolder;
    private readonly IAttachmentLog? _log;
    private readonly TimeProvider _time;

    public AttachmentRouter(
        IFileStore store,
        string rootFolder,
        IAttachmentLog? log = null,
        TimeProvider? timeProvider = null)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _rootFolder = rootFolder ?? throw new ArgumentNullException(nameof(rootFolder));
        _log = log;
        _time = timeProvider ?? TimeProvider.System;
    }

    /// <returns>La ruta donde se guardó, o null si el adjunto se ignoró.</returns>
    public string? Route(string supplier, string fileName, byte[] content)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (!AttachmentClassifier.IsSupported(fileName))
            return null;

        var folder = Path.Combine(_rootFolder, FileNameSanitizer.Sanitize(supplier));
        var safeName = FileNameSanitizer.Sanitize(fileName);
        var baseName = Path.GetFileNameWithoutExtension(safeName);
        var extension = Path.GetExtension(safeName);

        var target = Path.Combine(folder, safeName);
        var counter = 1;
        while (_store.Exists(target))
        {
            target = Path.Combine(folder, $"{baseName}_{counter}{extension}");
            counter++;
        }

        _store.Save(target, content);
        _log?.Record(new ProcessedAttachment(supplier, fileName, target, content.LongLength, _time.GetUtcNow()));
        return target;
    }
}
