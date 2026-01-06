using MediatR;
using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class CreateContractHandler : IRequestHandler<CreateContractCommand, Guid>
    {
        private readonly IContractRepository _contractRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPropertyRepository _propertyRepository;

        public CreateContractHandler(IContractRepository contractRepository, IUserRepository userRepository, IPropertyRepository propertyRepository)
        {
            _contractRepository = contractRepository;
            _userRepository = userRepository;
            _propertyRepository = propertyRepository;
        }

        public async Task<Guid> Handle(CreateContractCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.TenantId) ?? throw new KeyNotFoundException("Tenant not found.");
            
            var property = await _propertyRepository.GetByIdAsync(request.PropertyId) ?? throw new KeyNotFoundException("Property not found.");

            // recuperar o template de contrato mais recente associado à propriedade

            var contract = new Domain.Entities.Contract(
                request.PropertyId,
                request.TenantId,
                request.StartDate,
                request.ContractTime,
                request.MonthlyRent,
                request.DepositAmount,
                request.PaymentDueDay,
                Guid.NewGuid() // substituir pela lógica correta para obter o ContractTemplateVersionId
                               //property.ContractTemplate.Versions.OrderByDescending(v => v.Version).First().Id
            );

            contract.EndDate = Domain.Entities.Contract.CalculateEndDate(contract.StartDate, contract.ContractTime);

            var createdContract = await _contractRepository.CreateAsync(contract);

            // montar o objeto do contrato após a criação com sucesso
            return createdContract.Id;
        }
    }
}
