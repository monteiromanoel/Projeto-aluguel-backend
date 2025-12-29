using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.Property;

namespace ProjetoAluguel.Application.Commands.Property
{
    public class CreatePropertyCommand : ICommand<Guid>
    {
        public CreatePropertyDto CreatePropertyDto { get; }

        public CreatePropertyCommand(CreatePropertyDto createPropertyDto)
        {
            CreatePropertyDto = createPropertyDto;
        }
    }
}
