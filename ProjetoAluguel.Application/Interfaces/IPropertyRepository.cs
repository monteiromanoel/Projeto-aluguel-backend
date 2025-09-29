using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IPropertyRepository
    {
        Task<Domain.Entities.Property> GetByIdAsync(Guid id);
        Task<List<Domain.Entities.Property>> GetByLandlordIdAsync(Guid landlordId);
        Task<Domain.Entities.Property> CreateAsync(Domain.Entities.Property property);
        Task<Domain.Entities.Property> UpdateAsync(Domain.Entities.Property property);
        Task<bool> DeleteAsync(Guid id);
    }
}
