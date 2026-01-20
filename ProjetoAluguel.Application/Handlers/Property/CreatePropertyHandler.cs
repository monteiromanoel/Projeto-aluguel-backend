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

        public async Task<Guid> HandleAsync(CreatePropertyCommand command, CancellationToken cancellationToken = default)
        {
            var property = new Domain.Entities.Property(
                command.CreatePropertyDto.LandlordId,
                command.CreatePropertyDto.PropertyType,
                command.CreatePropertyDto.CondoFee,
                command.CreatePropertyDto.PropertyTax,
                command.CreatePropertyDto.Description,
                command.CreatePropertyDto.ImagesUrl);

            Address address = new()
            {
                Id = Guid.NewGuid(),
                Street = command.CreatePropertyDto.Address.Street,
                Number = command.CreatePropertyDto.Address.Number,
                District = command.CreatePropertyDto.Address.District,
                City = command.CreatePropertyDto.Address.City,
                State = command.CreatePropertyDto.Address.State,
                ZipCode = command.CreatePropertyDto.Address.ZipCode,
                Complement = command.CreatePropertyDto.Address.Complement,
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
