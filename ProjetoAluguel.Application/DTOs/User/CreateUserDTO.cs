using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Application.DTOs.User
{
    public class CreateUserDTO
    {
        public string Name { get; set; }
        public string Document { get; set; }
        public UserTypeEnum UserType { get; set; }
        public Address? LandlordAddress { get; set; }
        public Contact[] Contacts { get; set; }
    }
}
