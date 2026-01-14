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

        public async Task<bool> Handle(CreateContractTemplateVersionCommand request, CancellationToken cancellationToken)
        {
            var contractTemplateVersion = new Domain.Entities.ContractTemplateVersion
            {
                Id = Guid.NewGuid(),
                ContractTemplateId = request.ContractTemplateId,
                Version = request.Version,
                Content = JsonSerializer.Serialize(request.Content),
                IsCurrent = request.IsCurrent,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdContractTemplateVersion = await _contractTemplateVersionRepository.AddAsync(contractTemplateVersion, cancellationToken);
            return createdContractTemplateVersion;
        }
    }
}
