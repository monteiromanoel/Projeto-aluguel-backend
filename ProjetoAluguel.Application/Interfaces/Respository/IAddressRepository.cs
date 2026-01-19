using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces.Respository
{
    public interface IAddressRepository
    {
        Task<Address?> GetByIdAsync(Guid id);
        Task<Address> CreateAsync(Address address, CancellationToken cancellationToken);
        Task<Address> UpdateAsync(Address address);
        Task<bool> DeleteAsync(Guid id);
    }
}
