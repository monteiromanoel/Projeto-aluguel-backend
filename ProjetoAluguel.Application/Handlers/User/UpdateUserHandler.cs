using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces.Respository;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class UpdateUserHandler : ICommandHandler<UpdateUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IAddressRepository _addressRepository;

        public UpdateUserHandler(IUserRepository userRepository, IAddressRepository addressRepository)
        {
            _userRepository = userRepository;
            _addressRepository = addressRepository;

        }

        public async Task<bool> HandleAsync(UpdateUserCommand command, CancellationToken cancellationToken = default)
        {
            var user = await _userRepository.GetByIdAsync(command.Id);
            if (user == null)
                return false;

            user.Name = command.Dto.Name;
            user.Document = command.Dto.Document;
            user.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(command.Dto.IdRegistryDocument))
            {
                user.IdRegistryDocument = command.Dto.IdRegistryDocument;
            }

            if (user.UserType == UserTypeEnum.Landlord && command.Dto.LandlordAddress != null)
            {
                var originalAddress = await _addressRepository.GetByIdAsync((Guid)user.AddressId);

                if (originalAddress == null) return false;
                originalAddress.Street = command.Dto.LandlordAddress.Street;
                originalAddress.City = command.Dto.LandlordAddress.City;
                originalAddress.District = command.Dto.LandlordAddress.District;
                originalAddress.Number = command.Dto.LandlordAddress.Number;
                originalAddress.State = command.Dto.LandlordAddress.State;
                originalAddress.ZipCode = command.Dto.LandlordAddress.ZipCode;
                originalAddress.Complement = command.Dto.LandlordAddress.Complement;
                originalAddress.UpdatedAt = DateTime.UtcNow;

                await _addressRepository.UpdateAsync(originalAddress);

            }

            await _userRepository.UpdateAsync(user);
            return true;
        }
    }
}
