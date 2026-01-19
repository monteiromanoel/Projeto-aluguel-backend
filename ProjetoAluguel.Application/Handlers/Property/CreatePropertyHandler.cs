using ProjetoAluguel.Application.Commands.Property;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class CreatePropertyHandler : ICommandHandler<CreatePropertyCommand, Guid>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IAddressRepository _addressRepository;

        public CreatePropertyHandler(IPropertyRepository propertyRepository, IAddressRepository addressRepository)
        {
            _propertyRepository = propertyRepository;
            _addressRepository = addressRepository;
        }

        public async Task<Guid> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
        {
            var property = new Domain.Entities.Property(
                request.CreatePropertyDto.LandlordId,
                request.CreatePropertyDto.PropertyType,
                request.CreatePropertyDto.CondoFee,
                request.CreatePropertyDto.PropertyTax,
                request.CreatePropertyDto.Description,
                request.CreatePropertyDto.ImagesUrl);

            Address address = new()
            {
                Id = Guid.NewGuid(),
                Street = request.CreatePropertyDto.Address.Street,
                Number = request.CreatePropertyDto.Address.Number,
                District = request.CreatePropertyDto.Address.District,
                City = request.CreatePropertyDto.Address.City,
                State = request.CreatePropertyDto.Address.State,
                ZipCode = request.CreatePropertyDto.Address.ZipCode,
                Complement = request.CreatePropertyDto.Address.Complement,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var createdAddress = await _addressRepository.CreateAsync(address, cancellationToken) ?? throw new Exception("Failed to create address. Aborting PropertyCreationHandler");
            
            property.AddressId = createdAddress.Id;

            var createdProperty = await _propertyRepository.CreateAsync(property);
            return createdProperty.Id;
        }
    }
}
