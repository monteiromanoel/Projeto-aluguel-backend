using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.Contract;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Commands.Contract
{
    public class RenderingContractCommand : ICommand<RenderedDocumentResultDto>
    {
        public Guid Id { get; }
        public RenderingTypeEnum RenderingType { get; }

        public RenderingContractCommand(Guid id, RenderingTypeEnum renderingType)
        {
            Id = id;
            RenderingType = renderingType;
        }
    }
}
