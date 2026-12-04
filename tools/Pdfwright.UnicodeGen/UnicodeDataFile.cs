using System.IO.Compression;

namespace Pdfwright.UnicodeGen;

/// <summary>
/// Opens a pinned Unicode data file. A file may also be stored gzipped next to where it belongs (<c>BidiTest.txt.gz</c> for
/// <c>BidiTest.txt</c>), for copies of the repository that can't carry the plain text; the bytes read are the same either way.
/// </summary>
public static class UnicodeDataFile
{
    /// <summary>Whether the file is there, plain or gzipped. An upload of the repository may leave a file out.</summary>
    public static bool Exists(string path) => File.Exists(path) || File.Exists(path + ".gz");

    /// <summary>The bytes of the file, from the plain file if it is there and from its <c>.gz</c> copy if not.</summary>
    public static byte[] ReadAllBytes(string path)
    {
        if (File.Exists(path))
        {
            return File.ReadAllBytes(path);
        }

        using FileStream file = File.OpenRead(path + ".gz");
        using GZipStream gzip = new(file, CompressionMode.Decompress);
        using MemoryStream bytes = new();
        gzip.CopyTo(bytes);
        return bytes.ToArray();
    }

    /// <summary>The lines of the file, read the same way as <see cref="ReadAllBytes"/>.</summary>
    public static IEnumerable<string> ReadLines(string path)
    {
        if (File.Exists(path))
        {
            return File.ReadLines(path);
        }

        return GzipLines(path + ".gz");
    }

    private static IEnumerable<string> GzipLines(string path)
    {
        using FileStream file = File.OpenRead(path);
        using GZipStream gzip = new(file, CompressionMode.Decompress);
        using StreamReader reader = new(gzip);
        while (reader.ReadLine() is { } line)
        {
            yield return line;
        }
    }
}
