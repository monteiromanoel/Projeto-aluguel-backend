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

            var contract = new Domain.Entities.Contract
            {
                PropertyId = request.PropertyId,
                TenantId = request.TenantId,
                StartDate = request.StartDate,
                ContractTime = request.ContractTime,
                MonthlyRent = request.MonthlyRent,
                DepositAmount = request.DepositAmount,
                IsActive = true,
                Version = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            contract.EndDate = Domain.Entities.Contract.CalculateEndDate(contract.StartDate, contract.ContractTime);

            var createdContract = await _contractRepository.CreateAsync(contract);

            // montar o objeto do contrato após a criação com sucesso
            return createdContract.Id;
        }
    }
}
