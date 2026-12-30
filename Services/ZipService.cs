using System.IO.Compression;
namespace eDorReport.Services;
public class ZipService {
 public async Task<List<(string FileName,string Content)>> ReadXmlFilesAsync(Stream input) {
  var result=new List<(string FileName,string Content)>();
  using var archive=new ZipArchive(input,ZipArchiveMode.Read,leaveOpen:true);
  foreach(var entry in archive.Entries) {
   if(!entry.FullName.EndsWith(".xml",StringComparison.OrdinalIgnoreCase))continue;
   if(entry.Length>15*1024*1024)throw new InvalidDataException("Zbyt duży plik XML w ZIP.");
   if(result.Count>=100)throw new InvalidDataException("Limit 100 plików XML.");
   using var reader=new StreamReader(entry.Open());
   result.Add((Path.GetFileName(entry.FullName),await reader.ReadToEndAsync()));
  }
  return result;
 }
}
