using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Application.Queries.Contract;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class GetContractByIdHandler : IQueryHandler<GetContractByIdQuery, Domain.Entities.Contract>
    {
        private readonly IContractRepository _contractRepository;

        public GetContractByIdHandler(IContractRepository contractRepository)
        {
            _contractRepository = contractRepository;
        }

        public async Task<Domain.Entities.Contract> Handle(GetContractByIdQuery request, CancellationToken cancellationToken)
        {
            return await _contractRepository.GetByIdAsync(request.Id);
        }
    }
}
