namespace eDorReport.Models;

public class EvidenceFile
{
    public string FileName { get; set; } = string.Empty;

    public string EvidenceType { get; set; } = string.Empty;

    public string XmlContent { get; set; } = string.Empty;

    public string EventId { get; set; } = string.Empty;

    public DateTime? EventTime { get; set; }
}