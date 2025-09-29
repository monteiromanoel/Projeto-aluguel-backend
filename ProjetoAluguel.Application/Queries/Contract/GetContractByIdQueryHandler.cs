using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;

namespace ProjetoAluguel.Application.Queries.Contract
{
    public class GetContractByIdQueryHandler : IQueryHandler<GetContractByIdQuery, Domain.Entities.Contract>
    {
        private readonly IContractRepository _contractRepository;

        public GetContractByIdQueryHandler(IContractRepository contractRepository)
        {
            _contractRepository = contractRepository;
        }

        public async Task<Domain.Entities.Contract> Handle(GetContractByIdQuery request, CancellationToken cancellationToken)
        {
            return await _contractRepository.GetByIdAsync(request.Id);
        }
    }
}
