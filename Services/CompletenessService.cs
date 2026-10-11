using eDorReport.Models;

namespace eDorReport.Services;

public class CompletenessService
{
    public bool IsComplete(List<DeliveryEvent> events)
    {
        var codes = events
            .Select(x => x.Code)
            .ToList();

        return
            codes.Contains("A1") &&
            codes.Contains("D3") &&
            (
                codes.Contains("D1") ||
                codes.Contains("E1")
            );
    }
}