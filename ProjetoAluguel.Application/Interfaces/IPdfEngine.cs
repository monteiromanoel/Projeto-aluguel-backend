using ProjetoAluguel.Application.Documents.RenderingDocument;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IPdfEngine
    {
        byte[] Generate(RenderedDocument document);
    }
}
