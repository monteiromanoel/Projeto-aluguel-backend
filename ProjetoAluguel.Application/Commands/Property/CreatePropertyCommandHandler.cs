using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Commands.Property
{
    public class CreatePropertyCommandHandler : ICommandHandler<CreatePropertyCommand, Guid>
    {
        private readonly IPropertyRepository _propertyRepository;

        public CreatePropertyCommandHandler(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }

        public async Task<Guid> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
        {
            var property = new Domain.Entities.Property
            {
                Id = Guid.NewGuid(),
                Address = request.Address,
                Description = request.Description,
                ImagesUrl = request.ImagesUrl ?? new List<string>(),
                LandlordId = request.LandlordId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdProperty = await _propertyRepository.CreateAsync(property);
            return createdProperty.Id;
        }
    }
}
