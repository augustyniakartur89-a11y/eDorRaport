using System.IO.Compression;

namespace eDorReport.Services;

public class ZipService
{
    public async Task<List<(string FileName, string Content)>>
        ReadXmlFilesAsync(Stream zipStream)
    {
        var result =
            new List<(string, string)>();

        using var archive =
            new ZipArchive(
                zipStream,
                ZipArchiveMode.Read);

        foreach (var entry in archive.Entries)
        {
            if (!entry.Name.EndsWith(".xml"))
                continue;

            using var stream =
                entry.Open();

            using var reader =
                new StreamReader(stream);

            var content =
                await reader.ReadToEndAsync();

            result.Add(
                (entry.Name, content));
        }

        return result;
    }
}