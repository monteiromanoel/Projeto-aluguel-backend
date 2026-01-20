using ProjetoAluguel.Application.Commands.ContractTemplate;
using ProjetoAluguel.Application.Commands.ContractTemplateVersion;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces.Respository;
using System.Net.Http.Json;
using System.Text.Json;

namespace ProjetoAluguel.Application.Handlers.ContractTemplateVersion
{
    public class CreateContractTemplateVersionHandler : ICommandHandler<CreateContractTemplateVersionCommand, bool>
    {
        private readonly IContractTemplateVersionRepository _contractTemplateVersionRepository;
        public CreateContractTemplateVersionHandler(IContractTemplateVersionRepository contractTemplateVersionRepository)
        {
            _contractTemplateVersionRepository = contractTemplateVersionRepository;
        }

        public async Task<bool> HandleAsync(CreateContractTemplateVersionCommand command, CancellationToken cancellationToken = default)
        {
            var contractTemplateVersion = new Domain.Entities.ContractTemplateVersion
            {
                Id = Guid.NewGuid(),
                ContractTemplateId = command.ContractTemplateId,
                Version = command.Version,
                Content = JsonSerializer.Serialize(command.Content),
                IsCurrent = command.IsCurrent,
                IsActive = command.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdContractTemplateVersion = await _contractTemplateVersionRepository.AddAsync(contractTemplateVersion, cancellationToken);
            return createdContractTemplateVersion;
        }
    }
}
