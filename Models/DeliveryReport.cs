using System.Collections.Generic;

namespace eDorReport.Models;

public class DeliveryReport
{
    public string MessageIdentifier { get; set; }
        = string.Empty;

    public string Sender { get; set; }
        = string.Empty;

    public string Recipient { get; set; }
        = string.Empty;

    public string ServiceType { get; set; }
        = "PURDE";

    public bool IsDelivered { get; set; }

    public bool IsComplete { get; set; }

    public string Status { get; set; } = "";

    public string ProcessState { get; set; } = "";

    public DateTime GeneratedAt { get; set; }

    public List<DeliveryEvent> Events
    {
        get;
        set;
    } = new();
}