using ProjetoAluguel.Application.Documents.RenderingDocument;
using ProjetoAluguel.Application.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace ProjetoAluguel.Infrastructure.Rendering.DocumentGenerators.Pdf
{
    public class QuestPdfEngine : IPdfEngine
    {
        public byte[] Generate(RenderedDocument doc)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);
                    page.Size(PageSizes.A4);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    page.Content().Column(col =>
                    {
                        // 🔹 Título
                        col.Item()
                            .AlignCenter()
                            .Text(doc.Title)
                            .Bold()
                            .FontSize(18)
                            .Underline();

                        col.Item().PaddingVertical(10);

                        // Header
                        col.Item().Text(doc.Header.Title);

                        foreach (var headerItem in doc.Header.Items)
                        { 
                            col.Item().Text($"{headerItem.Label} {headerItem.Content}");
                        }

                        col.Item().PaddingBottom(15);

                        // 🔹 Corpo
                        foreach (var section in doc.Sections)
                        {
                            if (!string.IsNullOrWhiteSpace(section.Title))
                            {
                                col.Item()
                                    .PaddingTop(10)
                                    .Text(section.Title)
                                    .Bold();
                            }

                            foreach (var p in section.Paragraphs)
                            {
                                col.Item()
                                    .PaddingBottom(5)
                                    .Text(p)
                                    .Justify();
                            }
                        }

                        // 🔹 Rodapé
                        if (doc.Footer != null)
                        {
                            col.Item().PaddingTop(20);

                            foreach (var sig in doc.Footer.Signatures)
                            {
                                col.Item()
                                    .PaddingBottom(20)
                                    .Text(sig);
                            }
                            col.Item()
                                .PaddingBottom(15)
                                .Text(doc.Footer.LocationAndDate);
                        }
                    });
                });
            }).GeneratePdf();
        }
    }
}
