using MediatR;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Commands.Contract
{
    public class CreateContractCommandHandler : IRequestHandler<CreateContractCommand, Guid>
    {
        private readonly IContractRepository _contractRepository;

        public CreateContractCommandHandler(IContractRepository contractRepository)
        {
            _contractRepository = contractRepository;
        }

        public async Task<Guid> Handle(CreateContractCommand request, CancellationToken cancellationToken)
        {
            var contract = new ProjetoAluguel.Domain.Entities.Contract
            {
                Id = Guid.NewGuid(),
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

            var createdContract = await _contractRepository.CreateAsync(contract);
            return createdContract.Id;
        }
    }
}
