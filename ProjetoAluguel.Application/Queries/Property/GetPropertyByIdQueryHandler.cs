using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Queries.Property
{
    public class GetPropertyByIdQueryHandler : IQueryHandler<GetPropertyByIdQuery, Domain.Entities.Property>
    {
        private readonly IPropertyRepository _propertyRepository;

        public GetPropertyByIdQueryHandler(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }

        public async Task<Domain.Entities.Property> Handle(GetPropertyByIdQuery request, CancellationToken cancellationToken)
        {
            return await _propertyRepository.GetByIdAsync(request.Id);
        }
    }
}
