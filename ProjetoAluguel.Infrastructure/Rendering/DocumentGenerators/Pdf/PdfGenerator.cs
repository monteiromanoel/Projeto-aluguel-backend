using ProjetoAluguel.Application.Documents.RenderingDocument;
using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Interfaces.DocumentBuilder;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Infrastructure.Rendering.DocumentGenerators.Pdf
{
    public class PdfGenerator : IDocumentBuilder
    {
        public RenderingTypeEnum Type => RenderingTypeEnum.PDF;
        private readonly IPdfEngine _engine;

        public PdfGenerator(IPdfEngine engine)
        {
            _engine = engine;
        }

        public Task<RenderedDocumentResultDto> BuildAsync(RenderedDocument content)
        {
            var pdfBytes = _engine.Generate(content);

            return Task.FromResult(new RenderedDocumentResultDto
            {
                Type = Type,
                ContentType = "application/pdf",
                FileName = $"contrato.pdf",
                Binary = pdfBytes
            });
        }
    }
}
