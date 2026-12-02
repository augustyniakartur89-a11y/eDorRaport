using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using eDorReport.Models;

namespace eDorReport.Services;

public class PdfService
{
    public byte[] GenerateReport(
        DeliveryReport report)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Content()
                    .Column(column =>
                    {
                        column.Item()
                            .Text("Raport Dowodowy e‑Doręczenia")
                            .FontSize(20)
                            .Bold();

                        column.Item().PaddingTop(10);

                        column.Item().Text(
                            $"Identyfikator wiadomości: {report.MessageIdentifier}");

                        column.Item().Text(
                            $"Nadawca: {report.Sender}");

                        column.Item().Text(
                            $"Adresat: {report.Recipient}");

                        column.Item().Text(
                            $"Status: {report.Status}");

                        column.Item().Text(
                            $"Stan procesu: {report.ProcessState}");

                        column.Item().PaddingTop(10);

                        column.Item().Text("Oś czasu:");

                        foreach (var item in report.Events)
                        {
                            column.Item().Text(
                                $"{item.EventTime:dd.MM.yyyy HH:mm} | " +
                                $"{item.Code} | " +
                                $"{item.Name}");
                        }
                    });
            });
        }).GeneratePdf();
        
    }
}