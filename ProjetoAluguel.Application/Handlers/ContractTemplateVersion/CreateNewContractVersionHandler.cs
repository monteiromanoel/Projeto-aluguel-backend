using ProjetoAluguel.Application.Commands.ContractTemplateVersion;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces.Respository;

namespace ProjetoAluguel.Application.Handlers.ContractTemplateVersion
{
    public class CreateNewContractVersionHandler : ICommandHandler<CreateNewContractVersionCommand, bool>
    {
        private readonly IContractTemplateVersionRepository _versionRepository;
        private readonly IContractTemplateRepository _contractTemplateRepository;

        public CreateNewContractVersionHandler(
            IContractTemplateVersionRepository versionRepository,
            IContractTemplateRepository contractTemplateRepository) 
        {
            _versionRepository = versionRepository;
            _contractTemplateRepository = contractTemplateRepository;
        }

        public async Task<bool> HandleAsync(CreateNewContractVersionCommand command, CancellationToken cancellationToken = default)
        {
            var contractTemplateVersion = await _versionRepository.GetByIdAsync(command.Id) 
                ?? throw new Exception($"Versão de contrato {command.Id} não encontrado");

            _ = await _contractTemplateRepository.GetByIdAsync(contractTemplateVersion.ContractTemplateId) 
                ?? throw new Exception($"Template de contrato {contractTemplateVersion.ContractTemplateId} não encontrado");
            
            var nextVersion = await _versionRepository.GetNextVersionNumberAsync(contractTemplateVersion.Id);

            await _versionRepository.SetAllAsNotCurrentAsync(contractTemplateVersion.ContractTemplateId);

            var newVersion = new Domain.Entities.ContractTemplateVersion
            {
                Id = Guid.NewGuid(),
                ContractTemplateId = contractTemplateVersion.ContractTemplateId,
                Content = command.dto.Content,
                Version = nextVersion,
                IsCurrent = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _versionRepository.AddAsync(newVersion, cancellationToken);
            return result;
        }
    }
}
