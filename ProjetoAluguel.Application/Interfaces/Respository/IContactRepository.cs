namespace ProjetoAluguel.Application.Interfaces.Respository
{
    public interface IContactRepository
    {
        Task<Domain.Entities.Contact?> GetByIdAsync(Guid id);
        Task<List<Domain.Entities.Contact>> GetByUserIdAsync(Guid userId);
        Task<Domain.Entities.Contact> CreateAsync(Domain.Entities.Contact contact);
        Task<Domain.Entities.Contact> CreateRangeAsync(List<Domain.Entities.Contact> contacts);
        Task<Domain.Entities.Contact> UpdateAsync(Domain.Entities.Contact contact);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> DeleteByUserIdAsync(Guid userId);
    }
}

