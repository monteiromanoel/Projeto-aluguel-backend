using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IAddressRepository
    {
        Task<Address?> GetByIdAsync(Guid id);
        Task<Address> CreateAsync(Address address);
        Task<Address> UpdateAsync(Address address);
        Task<bool> DeleteAsync(Guid id);
    }
}
