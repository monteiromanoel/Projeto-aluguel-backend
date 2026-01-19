using ProjetoAluguel.Application.DTOs.Address;
using ProjetoAluguel.Application.DTOs.Contact;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.DTOs.User
{
    public class CreateUserDTO
    {
        public string Name { get; set; }
        public string Document { get; set; }
        public string IdRegistryDocument { get; set; }
        public UserTypeEnum UserType { get; set; }
        public CreateAddressDto? LandlordAddress { get; set; }
        public CreateContactDto[] Contacts { get; set; }
    }
}
