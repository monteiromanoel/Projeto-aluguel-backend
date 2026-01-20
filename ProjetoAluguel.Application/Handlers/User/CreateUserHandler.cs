using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.DTOs.Address;
using ProjetoAluguel.Application.DTOs.Contact;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class CreateUserHandler : ICommandHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAddressRepository _addressRepository;
        private readonly IContactRepository _contactRepository;

        public CreateUserHandler(
            IUserRepository userRepository, 
            IAddressRepository addressRepository,
            IContactRepository contactRepository)
        {
            _userRepository = userRepository;
            _addressRepository = addressRepository;
            _contactRepository = contactRepository;
        }

        public async Task<Guid> HandleAsync(CreateUserCommand command, CancellationToken cancellationToken = default)
        {
            var user = new Domain.Entities.User
            {
                Id = Guid.NewGuid(),
                Name = command.CreateUserDTO.Name,
                Document = command.CreateUserDTO.Document,
                UserType = command.CreateUserDTO.UserType,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            if (!string.IsNullOrEmpty(command.CreateUserDTO.IdRegistryDocument))
            { 
                user.IdRegistryDocument = command.CreateUserDTO.IdRegistryDocument;
            }

            var createdUser = await _userRepository.CreateAsync(user);

            if (command.CreateUserDTO.Contacts != null && command.CreateUserDTO.Contacts.Length > 0)
            {
                await CreateContactsUser(createdUser.Id, command.CreateUserDTO.Contacts);
            }

            if (user.UserType == Domain.Enums.UserTypeEnum.Landlord && command.CreateUserDTO.LandlordAddress != null)
            {
                Guid createdAddressId = await CreateAddressUser(command.CreateUserDTO.LandlordAddress, cancellationToken);

                user.AddressId = createdAddressId;
                await _userRepository.UpdateAsync(user);
            }

            return createdUser.Id;
        }

        private async Task<Guid> CreateAddressUser(CreateAddressDto addressToCreate, CancellationToken cancellationToken)
        {
            Address address = AddressToEntity(addressToCreate);

            var createdAddress = await _addressRepository.CreateAsync(address, cancellationToken);

            return createdAddress == null ? throw new Exception("Erro ao criar o endereço do locador.") : createdAddress.Id;
        }

        private async Task CreateContactsUser(Guid userId, CreateContactDto[] contactsToCreate)
        {
            var contacts = new List<Contact>();
            foreach (var contactDto in contactsToCreate)
            { 
                var contact = ContactToEntity(userId, contactDto);
                contacts.Add(contact);
            }
            
            await _contactRepository.CreateRangeAsync(contacts);
        }

        private static Contact ContactToEntity(Guid userId, CreateContactDto dto)
        {
            return new Contact
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ContactType = dto.ContactType,
                ContactValue = dto.ContactValue,
                IsPrimary = dto.IsPrimary,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        private static Address AddressToEntity(CreateAddressDto addressToCreate)
        {
            Address address = new()
            {
                Id = Guid.NewGuid(),
                Street = addressToCreate.Street,
                Number = addressToCreate.Number,
                District = addressToCreate.District,
                City = addressToCreate.City,
                State = addressToCreate.State,
                ZipCode = addressToCreate.ZipCode,
                Complement = addressToCreate.Complement,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            return address;
        }
    }
}
