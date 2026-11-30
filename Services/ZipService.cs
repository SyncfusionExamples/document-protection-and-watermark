using Syncfusion.Compression.Zip;

namespace DocumentProtectionWatermark.Services;

/// <summary>Creates ZIP archives with Syncfusion.Compression, optionally protected with an AES 256-bit password.</summary>
public class ZipService
{
    public byte[] Create(IEnumerable<(string Name, byte[] Data)> files, string? password = null)
    {
        var archive = new ZipArchive();
        foreach (var (name, data) in files)
            archive.AddItem(new ZipArchiveItem(archive, Path.GetFileName(name), new MemoryStream(data), true, Syncfusion.Compression.FileAttributes.Normal));

        if (!string.IsNullOrEmpty(password))
            archive.Protect(password, EncryptionAlgorithm.AES256);

        using var ms = new MemoryStream();
        archive.Save(ms, true);
        archive.Close();
        return ms.ToArray();
    }
}

