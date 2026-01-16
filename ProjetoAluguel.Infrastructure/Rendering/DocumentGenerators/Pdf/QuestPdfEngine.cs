using ProjetoAluguel.Application.Documents.RenderingDocument;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Enums;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace ProjetoAluguel.Infrastructure.Rendering.DocumentGenerators.Pdf
{
    public class QuestPdfEngine : IPdfEngine
    {
        public byte[] Generate(RenderedDocument doc)
        {
            var firstFooter = doc.Footer.Items.First();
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
                            col.Item().PaddingTop(25);

                            if (!string.IsNullOrWhiteSpace(doc.Footer.Title))
                            {
                                col.Item()
                                    .PaddingBottom(15)
                                    .Text(doc.Footer.Title);
                            }

                            foreach (var item in doc.Footer.Items)
                            {
                                RenderFooterItem(col, item);
                            }
                        }
                    });
                });
            }).GeneratePdf();
        }

        private static void RenderFooterItem(ColumnDescriptor col, FooterItem item)
        {
            col.Item()
                .Height(22)
                .Row(row =>
                {
                    foreach (var part in item.Parts)
                    {
                        switch (part)
                        {
                            case TextPart text:
                                row.AutoItem()
                                    .AlignBottom() 
                                    .Text(text.Text)
                                    .Bold();
                                break;

                            case UnderlinePart underline:
                                row.ConstantItem(ResolveUnderlineWidth(underline.Size))
                                    .AlignBottom() 
                                    .LineHorizontal(1);
                                break;
                        }
                    }
                });

            col.Item().PaddingBottom(18);
        }

        private static float ResolveUnderlineWidth(UnderlineSize size) =>
            size switch
            {
                UnderlineSize.Small => 80f,
                UnderlineSize.Medium => 140f,
                UnderlineSize.Large => 300f,
                _ => 140f
            };
    }
}
