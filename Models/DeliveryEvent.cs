namespace eDorReport.Models;

public class DeliveryEvent
{
    public string EventId { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

public string SenderName { get; set; } = "";

public string RecipientName { get; set; } = "";

    public string? ErrorCode { get; set; }

public string? ErrorDescription { get; set; }

public string Category { get; set; } = "";

public bool IsError { get; set; }

    public DateTime EventTime { get; set; }

    public string Description { get; set; } = string.Empty;

    public string MessageIdentifier { get; set; }
        = string.Empty;

    public TimeSpan? DurationFromPrevious

    
    {
        get;
        set;
    }
}