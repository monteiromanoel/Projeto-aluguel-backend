using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Interfaces.Respository
{
    public interface IUserRepository
    {
        Task<User> GetByIdAsync(Guid id);
        Task<List<User>> GetByTypeAsync(UserTypeEnum userType);
        Task<User> CreateAsync(User user);
        Task<bool> UpdateAsync(User user);
        Task<bool> DeleteAsync(Guid id);
        Task<User> GetUserByDocumentAsync(string document);
    }
}
