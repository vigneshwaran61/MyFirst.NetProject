using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

public class PDFService
{
    public byte[] GenerateAccountPdf(PDFDto model)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Header()
                    .Text("Account Details")
                    .FontSize(20)
                    .Bold();

                page.Content().Column(col =>
                {
                    col.Item().Text($"Username: {model.Username}");
                    col.Item().Text($"Email: {model.Email}");
                    col.Item().Text($"Full Name: {model.firstname}");
                    col.Item().Text($"Created At: {model.lastname}");
                });

                page.Footer()
                    .AlignCenter()
                    .Text(x =>
                    {
                        x.Span("Generated on ");
                        x.Span(DateTime.Now.ToString("dd MMM yyyy"));
                    });
            });
        }).GeneratePdf();
    }
}