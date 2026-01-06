using MediatR;

namespace ProjetoAluguel.Application.Commands.ContractTemplate
{
    public class CreateContractTemplateCommand : IRequest<bool>
    {
        public string Name { get; set; }
        public bool IsActive { get; set; }

        public CreateContractTemplateCommand(string name, bool isActive)
        {
            Name = name;
            IsActive = isActive;
        }
    }
}
