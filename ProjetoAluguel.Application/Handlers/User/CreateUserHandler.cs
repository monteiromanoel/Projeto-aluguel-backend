using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class CreateUserHandler : ICommandHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAddressRepository _addressRepository;

        public CreateUserHandler( IUserRepository userRepository, IAddressRepository addressRepository )
        {
            _userRepository = userRepository;
            _addressRepository = addressRepository;
        }

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var user = new Domain.Entities.User
            {
                Id = Guid.NewGuid(),
                Name = request.CreateUserDTO.Name,
                Document = request.CreateUserDTO.Document,
                UserType = request.CreateUserDTO.UserType,
                Contacts = request.CreateUserDTO.Contacts.ToList()
            };

            if (user.UserType == Domain.Enums.UserTypeEnum.Landlord) 
            {
                Address address = new()
                {
                    Id = Guid.NewGuid(),
                    Street = request.CreateUserDTO.LandlordAddress!.Street,
                    Number = request.CreateUserDTO.LandlordAddress.Number,
                    District = request.CreateUserDTO.LandlordAddress.District,
                    City = request.CreateUserDTO.LandlordAddress.City,
                    State = request.CreateUserDTO.LandlordAddress.State,
                    ZipCode = request.CreateUserDTO.LandlordAddress.ZipCode,
                    Complement = request.CreateUserDTO.LandlordAddress.Complement
                };
                var createdAddress = await _addressRepository.CreateAsync(address);
                
                if (createdAddress == null)
                {
                    throw new Exception("Erro ao criar o endereço do locador.");
                }

                user.AddressId = createdAddress.Id;
            }

            var createdUser = await _userRepository.CreateAsync(user);
            return createdUser.Id;
        }
    }
}
