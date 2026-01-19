using ProjetoAluguel.Application.DTOs.Property;
using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces.Respository
{
    public interface IPropertyRepository
    {
        Task<Property> GetByIdAsync(Guid id);
        Task<List<Property>> GetByLandlordIdAsync(Guid landlordId);
        Task<Property> CreateAsync(Property property); // change to bool
        Task<Property> UpdateAsync(Property property);
        Task<bool> DeleteAsync(Guid id);
    }
}
