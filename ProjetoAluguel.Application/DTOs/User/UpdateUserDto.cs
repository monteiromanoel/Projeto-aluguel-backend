using ProjetoAluguel.Application.DTOs.Address;
using ProjetoAluguel.Application.DTOs.Contact;

namespace ProjetoAluguel.Application.DTOs.User
{
    public class UpdateUserDto
    {
        public string Name { get; set; }
        public string Document { get; set; }
        public string IdRegistryDocument { get; set; }
        public UpdateAddressDto? LandlordAddress { get; set; }
        //public CreateContactDto[]? Contacts { get; set; }
    }
}
