using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.DTOs.Contact
{
    public class CreateContactDto
    {
        public Guid UserId { get; set; }
        public ContactTypeEnum ContactType { get; set; }
        public string ContactValue { get; set; }
        public bool IsPrimary { get; set; }
    }
}
