using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Commands.Property
{
    public class CreatePropertyCommandHandler : ICommandHandler<CreatePropertyCommand, Guid>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IAddressRepository _addressRepository;

        public CreatePropertyCommandHandler(IPropertyRepository propertyRepository, IAddressRepository addressRepository)
        {
            _propertyRepository = propertyRepository;
            _addressRepository = addressRepository;
        }

        public async Task<Guid> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
        {
            var property = new Domain.Entities.Property
            {
                Id = Guid.NewGuid(),
                Description = request.Description,
                ImagesUrl = request.ImagesUrl ?? new List<string>(),
                LandlordId = request.LandlordId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var address = await _addressRepository.CreateAsync(request.Address);
            property.AddressId = address.Id;

            var createdProperty = await _propertyRepository.CreateAsync(property);
            return createdProperty.Id;
        }
    }
}
