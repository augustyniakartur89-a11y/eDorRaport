using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace eDorReport.Services;

public class PdfService
{
    public byte[] GenerateReport(
        string messageId,
        string status,
        string completeness)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Content()
                    .Column(column =>
                    {
                        column.Item().Text("Raport Dowodowy e‑Doręczenia")
                            .FontSize(20)
                            .Bold();

                        column.Item().PaddingTop(10);

                        column.Item().Text($"Identyfikator wiadomości: {messageId}");

                        column.Item().Text($"Data analizy: {DateTime.Now:dd.MM.yyyy HH:mm}");

                        column.Item().Text($"Status: {status}");

                        column.Item().Text($"Kompletność: {completeness}");

                        column.Item().PaddingTop(10);

                        column.Item().Text("Oś czasu:");

                        column.Item().Text("A1 Przyjęcie przesyłki");
                        column.Item().Text("B1 Potwierdzenie nadania");
                        column.Item().Text("D3 Udostępnienie adresatowi");
                        column.Item().Text("D1 Doręczenie");
                        column.Item().Text("E1 Odebranie");
                    });
            });
        }).GeneratePdf();
    }
}
