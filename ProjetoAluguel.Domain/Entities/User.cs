using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Domain.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Document { get; set; }
        public string IdRegistryDocument { get; set; }
        public UserTypeEnum UserType { get; set; }
        public List<Contact> Contacts { get; set; } = new List<Contact>();
        
        // somente caso o usuário seja do tipo Landlord
        public Guid? AddressId { get; set; } 
        public Address? Address { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
