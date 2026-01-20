using ProjetoAluguel.Application.Commands.ContractTemplate;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces.Respository;

namespace ProjetoAluguel.Application.Handlers.ContractTemplate
{
    public class CreateContractTemplateHandler : ICommandHandler<CreateContractTemplateCommand, bool>
    {
        private readonly IContractTemplateRepository _contractTemplateRepository;

        public CreateContractTemplateHandler(IContractTemplateRepository contractTemplateRepository)
        {
            _contractTemplateRepository = contractTemplateRepository;
        }

        public async Task<bool> HandleAsync(CreateContractTemplateCommand command, CancellationToken cancellationToken = default)
        {
            var contractTemplate = new Domain.Entities.ContractTemplate
            {
                Id = Guid.NewGuid(),
                Name = command.Name,
                IsActive = command.IsActive,
            };
            var createdContractTemplate = await _contractTemplateRepository.AddAsync(contractTemplate, cancellationToken);
            return createdContractTemplate;
        }
    }
}
