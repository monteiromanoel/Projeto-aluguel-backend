using ProjetoAluguel.Application.Interfaces;
using QuestPDF.Fluent;

namespace ProjetoAluguel.Infrastructure.Rendering.DocumentGenerators.Pdf
{
    public class QuestPdfEngine : IPdfEngine
    {
        public byte[] Generate(string content)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(40);

                    page.Content()
                        .Text(content)
                        .FontSize(12)
                        .LineHeight(1.5f);
                });
            });

            return document.GeneratePdf();
        }
    }
}
