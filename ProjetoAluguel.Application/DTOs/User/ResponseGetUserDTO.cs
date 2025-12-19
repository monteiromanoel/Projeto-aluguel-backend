using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Application.DTOs.User
{
    public class ResponseGetUserDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Document { get; set; }
        public UserTypeEnum UserType { get; set; }
        public List<Contact> Contacts { get; set; } = new List<Contact>();
        public Address? Address { get; set; }

        public async Task<ResponseGetUserDTO> FromEntity(Domain.Entities.User user)
        { 
            this.Id = user.Id;
            this.Name = user.Name;
            this.Document = user.Document;
            this.UserType = user.UserType;
            this.Contacts = user.Contacts;
            return this;
        }
    }
}
