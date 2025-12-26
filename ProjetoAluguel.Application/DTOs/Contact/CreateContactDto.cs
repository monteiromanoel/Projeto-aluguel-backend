using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.DTOs.Contact
{
    public class CreateContactDto
    {
        public Guid UserId { get; set; }
        public ContactTypeEnum ContactType { get; set; }
        public string ContactValue { get; set; }
        public bool IsPrimary { get; set; }

        public static Domain.Entities.Contact ToEntity(Guid userId, CreateContactDto dto)
        {
            return new Domain.Entities.Contact
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ContactType = dto.ContactType,
                ContactValue = dto.ContactValue,
                IsPrimary = dto.IsPrimary,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}
