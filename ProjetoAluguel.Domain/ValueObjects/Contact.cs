using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Domain.ValueObjects
{
    public class Contact
    {
        public Guid Id { get; set; }
        public ContactTypeEnum ContactType { get; set; }
        public string ContactValue { get; set; }
        public Guid UserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Contact()
        {
            CreatedAt = DateTime.Now;
            UpdatedAt = DateTime.Now;
        }
    }
}
