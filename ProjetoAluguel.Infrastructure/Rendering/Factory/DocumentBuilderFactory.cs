using ProjetoAluguel.Application.Interfaces.DocumentBuilder;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Infrastructure.Rendering.Factory
{
    public class DocumentBuilderFactory : IDocumentBuilderFactory
    {
        private readonly IEnumerable<IDocumentBuilder> _builders;

        public DocumentBuilderFactory(IEnumerable<IDocumentBuilder> builders)
        {
            _builders = builders;
        }

        public IDocumentBuilder Get(RenderingTypeEnum type)
        {
            var builder = _builders.FirstOrDefault(b => b.Type == type);
            
            return builder == null ? throw new InvalidOperationException($"No document builder for type {type}") : builder;
        }
    }
}
