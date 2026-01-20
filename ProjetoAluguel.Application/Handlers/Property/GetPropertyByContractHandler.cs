using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Application.Queries.Property;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class GetPropertyByContractHandler : IQueryHandler<GetPropertyByContractQuery, List<Domain.Entities.Property>>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IContractRepository _contractRepository;

        public GetPropertyByContractHandler(
            IPropertyRepository propertyRepository,
            IContractRepository contractRepository)
        {
            _propertyRepository = propertyRepository;
            _contractRepository = contractRepository;
        }

        public async Task<List<Domain.Entities.Property>> HandleAsync(GetPropertyByContractQuery query, CancellationToken cancellationToken = default)
        {
            var contract = await _contractRepository.GetByIdAsync(query.ContractId);
            if (contract == null)
                return new List<Domain.Entities.Property>();

            var property = await _propertyRepository.GetByIdAsync(contract.PropertyId);
            if (property == null)
                return new List<Domain.Entities.Property>();

            return new List<Domain.Entities.Property> { property };
        }
    }
}
