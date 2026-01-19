using MediatR;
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

        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByIdAsync(request.Id);
            if (user == null)
                return false;

            user.Name = request.Dto.Name;
            user.Document = request.Dto.Document;
            user.UpdatedAt = DateTime.UtcNow;

            if (!string.IsNullOrEmpty(request.Dto.IdRegistryDocument))
            {
                user.IdRegistryDocument = request.Dto.IdRegistryDocument;
            }

            if (user.UserType == UserTypeEnum.Landlord && request.Dto.LandlordAddress != null)
            {
                var originalAddress = await _addressRepository.GetByIdAsync((Guid)user.AddressId);

                if (originalAddress == null) return false;
                originalAddress.Street = request.Dto.LandlordAddress.Street;
                originalAddress.City = request.Dto.LandlordAddress.City;
                originalAddress.District = request.Dto.LandlordAddress.District;
                originalAddress.Number = request.Dto.LandlordAddress.Number;
                originalAddress.State = request.Dto.LandlordAddress.State;
                originalAddress.ZipCode = request.Dto.LandlordAddress.ZipCode;
                originalAddress.Complement = request.Dto.LandlordAddress.Complement;
                originalAddress.UpdatedAt = DateTime.UtcNow;

                await _addressRepository.UpdateAsync(originalAddress);

            }

            await _userRepository.UpdateAsync(user);
            return true;
        }
    }
}
