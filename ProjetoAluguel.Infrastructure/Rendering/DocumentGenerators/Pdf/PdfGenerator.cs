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

        public Task<string> BuildAsync(string content)
        {
            var bytes = _engine.Generate(content);
            return Task.FromResult(Convert.ToBase64String(bytes));
        }

        public Task<RenderedDocumentResultDto> BuildAsync(RenderedDocument document)
        {
            throw new NotImplementedException();
        }
    }
}
