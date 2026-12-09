namespace SupplierMail.Core;

/// <summary>
/// Abstracción del disco. En producción guardaría en una carpeta de red;
/// en las pruebas la sustituimos por un doble (NSubstitute) para no tocar el disco.
/// </summary>
public interface IFileStore
{
    bool Exists(string path);
    void Save(string path, byte[] content);
}
