using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces.Respository;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class CreateContractHandler : ICommandHandler<CreateContractCommand, Guid>
    {
        private readonly IContractRepository _contractRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPropertyRepository _propertyRepository;
        private readonly IContractTemplateRepository _contractTemplateRepository;
        private readonly IContractTemplateVersionRepository _contractTemplateVersionRepository;

        public CreateContractHandler(
            IContractRepository contractRepository,
            IUserRepository userRepository,
            IPropertyRepository propertyRepository,
            IContractTemplateRepository contractTemplateRepository,
            IContractTemplateVersionRepository contractTemplateVersionRepository)
        {
            _contractRepository = contractRepository;
            _userRepository = userRepository;
            _propertyRepository = propertyRepository;
            _contractTemplateRepository = contractTemplateRepository;
            _contractTemplateVersionRepository = contractTemplateVersionRepository;
        }

        public async Task<Guid> HandleAsync(CreateContractCommand command, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(command.TenantId) ?? throw new KeyNotFoundException("Tenant not found.");

            var property = await _propertyRepository.GetByIdAsync(command.PropertyId) ?? throw new KeyNotFoundException("Property not found.");

            var existingContract = await _contractRepository.GetByPropertyIdAsync(property.Id);
            if (existingContract != null)
                throw new InvalidOperationException("Property already has an active contract.");

            var template = await _contractTemplateRepository.GetByNameAsync(property.PropertyType.ToString().ToLowerInvariant());
            if (template is null || !template.IsActive)
                throw new KeyNotFoundException("Contract template not available.");

            var templateVersion = await _contractTemplateVersionRepository.GetByTemplateAndVersionAsync(template.Id, command.ContractTemplateVersion)
                ?? throw new KeyNotFoundException("Contract template version not found.");

            var contract = new Domain.Entities.Contract(
                command.PropertyId,
                command.TenantId,
                command.StartDate,
                command.ContractTime,
                command.MonthlyRent,
                command.DepositAmount,
                command.PaymentDueDay,
                templateVersion.Id
            );

            contract.EndDate = Domain.Entities.Contract.CalculateEndDate(contract.StartDate, contract.ContractTime);

            var createdContract = await _contractRepository.CreateAsync(contract);

            return createdContract.Id;
        }
    }
}
